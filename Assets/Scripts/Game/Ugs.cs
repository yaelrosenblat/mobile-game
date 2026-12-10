
// using System;
// using System.Threading.Tasks;
// using UnityEngine;
// using Unity.Services.Core;
// using Unity.Services.Core.Environments;
// using Unity.Services.Authentication;

// public static class Ugs
// {
//     public static async Task<bool> StartAsync()
//     {
//         try
//         {
//             var options = new InitializationOptions()
//                 .SetEnvironmentName("development");

//             await UnityServices.InitializeAsync(options);

//             if (!AuthenticationService.Instance.IsSignedIn)
//             {
//                 await AuthenticationService.Instance.SignInAnonymouslyAsync();
//             }

//             Debug.Log($"Player ID: {AuthenticationService.Instance.PlayerId}");

//             return true;
//         }
//         catch (Exception e)
//         {
//             Debug.LogWarning($"Offline: {e.Message}");
//             return false;
//         }
//     }
// }
