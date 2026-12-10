using System;using System.Threading.Tasks;using UnityEngine;using Unity.Services.Authentication;using Unity.Services.CloudSave;
class Program{
static int count;
static void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine("PASS "+n);count++;}
static async Task Main(){
PlayerPrefs.SetInt("coins",42);await Ugs.StartAsync();var guest=new CloudSaveGameService();Services.Save=guest;await guest.LoadAsync();
Check(guest.GetInt("coins")==42,"legacy guest progress migrated");
await Ugs.UseAccountAsync("guestname","Strong1!pass",true);
Check(AuthenticationService.Instance.LinkedId=="guest"&&Ugs.PlayerId=="guest"&&Services.Save.GetInt("coins")==42,"registration links guest and preserves progress");
var cloud=CloudSaveService.Instance.Data.Player;cloud.Remote["returning"]=new(){{"coins",900},{"Level",6}};
await Ugs.UseAccountAsync("returning","Strong1!pass",false);
Check(Services.Save.GetInt("coins")==900&&Services.Save.GetInt("Level")==6,"returning account restores cloud values");
Check(cloud.Remote["guest"]["coins"]==42,"switch does not overwrite previous cloud save");
var before=Services.Save;await Ugs.UseAccountAsync("someone","wrong",false);
Check(Ugs.PlayerId=="returning"&&Services.Save==before,"bad password restores prior session and service");
await Ugs.UseAccountAsync("newplayer","Strong1!pass",false);
Check(Services.Save.GetInt("coins")==0&&Services.Save.GetInt("Level")==1,"empty account does not inherit guest or previous account values");
var old=(CloudSaveGameService)Services.Save;cloud.Block=new();old.SetInt("coins",70);
var switching=Ugs.UseAccountAsync("returning","Strong1!pass",false);
Check(!switching.IsCompleted&&Ugs.PlayerId=="newplayer","account switch waits for in-flight upload");
cloud.Block.SetResult(true);cloud.Block=null;await switching;
Check(cloud.Remote["newplayer"]["coins"]==70&&Services.Save.GetInt("coins")==900,"delayed upload stays with original player");
old.SetInt("coins",99);Check(Services.Save.GetInt("coins")==900&&cloud.Remote["returning"]["coins"]==900,"stale service cannot write into new account");
cloud.FailLoad=true;await Ugs.UseAccountAsync("newplayer","Strong1!pass",false);
Check(Services.Save.GetInt("coins")==99&&!((CloudSaveGameService)Services.Save).CloudReady,"cloud failure keeps only selected player's local data");
cloud.FailLoad=false;await ((CloudSaveGameService)Services.Save).LoadAsync();Check(cloud.Remote["newplayer"]["coins"]==99,"retry uploads pending selected-player changes");
Console.WriteLine(count+" checks passed");
}}
