using System; using System.Collections.Generic; using System.Threading.Tasks;
namespace UnityEngine {
 public static class Debug { public static void LogWarning(object x){} }
 public static class PlayerPrefs {
 public static Dictionary<string,object> D=new();
 public static bool HasKey(string k)=>D.ContainsKey(k);
 public static int GetInt(string k,int f=0)=> D.TryGetValue(k,out var v)?(int)v:f;
 public static string GetString(string k,string f="")=>D.TryGetValue(k,out var v)?(string)v:f;
 public static void SetInt(string k,int v)=>D[k]=v;
 public static void SetString(string k,string v)=>D[k]=v;
 public static void Save(){}
 }
}
namespace UnityEngine.SceneManagement {public static class SceneManager{public static void LoadScene(string s){} }}
namespace Unity.Services.Core {
 public enum ServicesInitializationState { Uninitialized,Initialized }
 public class InitializationOptions{}
 public static class UnityServices {public static ServicesInitializationState State;public static Task InitializeAsync(InitializationOptions x){State=ServicesInitializationState.Initialized;return Task.CompletedTask;}}
 public class RequestFailedException:Exception{public int ErrorCode=100;}
}
namespace Unity.Services.Core.Environments{public static class Ext{public static Unity.Services.Core.InitializationOptions SetEnvironmentName(this Unity.Services.Core.InitializationOptions o,string e)=>o;}}
namespace Unity.Services.Authentication {
 public static class AuthenticationService{public static Auth Instance=new();}
 public class Auth {
 public bool IsSignedIn;public string PlayerId=""; public bool SessionTokenExists=>cached!="";string cached="";
 public string LinkedId;
 public void SignOut(){IsSignedIn=false;}
 public Task SignInAnonymouslyAsync(){PlayerId=cached==""?"guest":cached;cached=PlayerId;IsSignedIn=true;return Task.CompletedTask;}
 public Task AddUsernamePasswordAsync(string u,string p){LinkedId=PlayerId;return Task.CompletedTask;}
 public Task SignInWithUsernamePasswordAsync(string u,string p){if(p=="wrong")throw new Unity.Services.Core.RequestFailedException();PlayerId=u;cached=u;IsSignedIn=true;return Task.CompletedTask;}
 }
}
namespace Unity.Services.CloudSave {
 public class Value{int n;public Value(int x){n=x;}public T GetAs<T>()=>(T)(object)n;}
 public class Item{public Value Value;public Item(int n){Value=new(n);}}
 public static class CloudSaveService{public static Cloud Instance=new();}
 public class Cloud{public Data Data=new();}public class Data{public Player Player=new();}
 public class Player {
 public Dictionary<string,Dictionary<string,int>> Remote=new();public TaskCompletionSource<bool> Block;
 public List<string> Writes=new();public bool FailLoad;
 public Task<Dictionary<string,Item>> LoadAsync(HashSet<string> keys){if(FailLoad)throw new Exception();var id=Unity.Services.Authentication.AuthenticationService.Instance.PlayerId;var r=new Dictionary<string,Item>();if(Remote.TryGetValue(id,out var d))foreach(var k in keys)if(d.ContainsKey(k))r[k]=new(d[k]);return Task.FromResult(r);}
 public async Task SaveAsync(Dictionary<string,object> values){var id=Unity.Services.Authentication.AuthenticationService.Instance.PlayerId;Writes.Add(id);var snap=new Dictionary<string,object>(values);if(Block!=null)await Block.Task;if(!Remote.ContainsKey(id))Remote[id]=new();foreach(var p in snap)Remote[id][p.Key]=(int)p.Value;}
 }
}
public static class Services{public static ISaveService Save;}
