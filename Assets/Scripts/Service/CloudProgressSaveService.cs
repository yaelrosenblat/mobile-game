using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using LoadOptions = Unity.Services.CloudSave.Models.Data.Player.LoadOptions;
using SaveOptions = Unity.Services.CloudSave.Models.Data.Player.SaveOptions;
using UnityEngine;
using UnityEngine.Scripting;

// Gameplay writes a complete local transaction first. The backend serializes cloud requests.
public sealed class CloudProgressSaveService : ISaveService
{
    private const string CloudKey = "grocery_progress_v1";
    private const string ActivePlayerKey = "grocery.activePlayer";
    private const string LocalPrefix = "grocery.progress.";
    private static readonly string[] LegacyKeys = { "coins", "Level", "upgrade_level", "level_reward_claimed" };

    [Preserve]
    private sealed class Snapshot
    {
        public string revision;
        public Dictionary<string, int> values = new Dictionary<string, int>();
    }

    [Preserve]
    private sealed class Cache
    {
        public Snapshot progress = new Snapshot();
        public string cloudLock;
        public string uploadingRevision;
        public bool dirty;
    }

    private Cache cache;
    public string PlayerId { get; private set; }
    public bool HasPendingChanges => cache.dirty;
    public event Action ProgressReplaced;

    public CloudProgressSaveService()
    {
        PlayerId = PlayerPrefs.GetString(ActivePlayerKey, "");
        cache = ReadCache(PlayerId);
        if (PlayerId.Length == 0 && !PlayerPrefs.HasKey(CacheKey("")))
        {
            foreach (string key in LegacyKeys)
                if (PlayerPrefs.HasKey(key))
                    cache.progress.values[key] = PlayerPrefs.GetInt(key);
            if (cache.progress.values.Count > 0)
                MarkChanged();
        }
    }

    private static string CacheKey(string id) => LocalPrefix + (id.Length == 0 ? "guest" : id);

    private static Cache ReadCache(string id)
    {
        string json = PlayerPrefs.GetString(CacheKey(id), "");
        return json.Length == 0 ? new Cache() : JsonConvert.DeserializeObject<Cache>(json);
    }

    private void Persist()
    {
        PlayerPrefs.SetString(CacheKey(PlayerId), JsonConvert.SerializeObject(cache));
        PlayerPrefs.Save();
    }

    public int GetInt(string key, int fallback = 0) =>
        cache.progress.values.TryGetValue(key, out int value) ? value : fallback;

    public void SetInt(string key, int value) => SetInts((key, value));

    public void SetInts(params (string key, int value)[] changes)
    {
        foreach (var change in changes)
            cache.progress.values[change.key] = change.value;
        MarkChanged();
    }

    private void MarkChanged()
    {
        cache.progress.revision = Guid.NewGuid().ToString("N");
        cache.dirty = true;
        Persist();
    }

    internal void SelectPlayer(string id)
    {
        if (id == PlayerId)
            return;

        // Only the first authenticated player inherits unclaimed, pre-login progress.
        bool switchingCache = PlayerId.Length != 0 || PlayerPrefs.HasKey(CacheKey(id));
        if (switchingCache)
            cache = ReadCache(id);

        PlayerId = id;
        PlayerPrefs.SetString(ActivePlayerKey, id);
        Persist();
        if (switchingCache) ProgressReplaced?.Invoke();
    }

    internal async Task SynchronizeAsync()
    {
        var player = CloudSaveService.Instance.Data.Player;
        var items = await player.LoadAsync(new HashSet<string> { CloudKey }, new LoadOptions());
        string writeLock = null;

        if (items.TryGetValue(CloudKey, out var item))
        {
            writeLock = item.WriteLock;
            if (writeLock != cache.cloudLock)
            {
                var remote = JsonConvert.DeserializeObject<Snapshot>(item.Value.GetAs<string>());
                if (remote == null || remote.values == null || string.IsNullOrEmpty(remote.revision))
                    throw new InvalidOperationException("Unrecognized grocery save.");

                // A write can reach the server even when the phone misses its acknowledgement.
                bool ourWrite = remote.revision == cache.uploadingRevision;
                cache.cloudLock = writeLock;
                cache.uploadingRevision = null;
                if (ourWrite)
                {
                    cache.dirty = cache.progress.revision != remote.revision;
                    Persist();
                }
                else
                {
                    cache.progress = remote;
                    cache.dirty = false;
                    Persist();
                    ProgressReplaced?.Invoke();
                }
            }
        }
        if (!cache.dirty && (writeLock != null || cache.progress.values.Count == 0))
            return;

        string revision = cache.progress.revision;
        cache.uploadingRevision = revision;
        Persist();
        var update = new SaveItem(JsonConvert.SerializeObject(cache.progress), writeLock);
        var locks = await player.SaveAsync(new Dictionary<string, SaveItem> { { CloudKey, update } }, new SaveOptions());
        cache.cloudLock = locks[CloudKey];
        cache.uploadingRevision = null;
        cache.dirty = cache.progress.revision != revision;
        Persist();
    }
}
