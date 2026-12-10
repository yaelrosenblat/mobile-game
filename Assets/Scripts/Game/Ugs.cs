
using System;
using System.Threading.Tasks;
using UnityEngine;

#if UNITY_SERVICES_CORE && UNITY_AUTHENTICATION
UNITY_SERVICES_CORE;UNITY_AUTHENTICATION
using Unity.Services.Core;
using Unity.Services.Authentication;
#endif

public static class Ugs
{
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

            Debug.Log($"Player ID: {AuthenticationService.Instance.PlayerId}");

            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Offline: {e.Message}");
            return false;
        }
#else
        Debug.LogWarning("Offline: Unity Gaming Services packages are not installed.");
        await Task.CompletedTask;
        return false;
#endif
    }
}

