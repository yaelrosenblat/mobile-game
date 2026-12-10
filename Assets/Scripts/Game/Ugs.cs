using System;
using System.Threading.Tasks;
using UnityEngine;

#if UNITY_SERVICES_CORE && UNITY_AUTHENTICATION
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Core.Environments;
#endif

public static class Ugs
{
    public static string PlayerId { get; private set; } = "Not signed in";

    public static async Task<bool> StartAsync()
    {
#if UNITY_SERVICES_CORE && UNITY_AUTHENTICATION
        try
        {
            var options = new InitializationOptions()
                .SetEnvironmentName("development");

            await UnityServices.InitializeAsync(options);

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            PlayerId = AuthenticationService.Instance.PlayerId;

            Debug.Log($"Player ID: {PlayerId}");
            return true;
        }
        catch (Exception e)
        {
            PlayerId = "Offline";
            Debug.LogWarning($"Offline: {e.Message}");
            return false;
        }
#else
        PlayerId = "Offline";
        Debug.LogWarning("UGS packages are not enabled.");
        await Task.CompletedTask;
        return false;
#endif
    }
}