using UnityEngine;

// Services.cs: where every script finds the services
public static class Services
{
    public static GameBackend Backend { get; set; }

    public static ISaveService Save { get; set; }

    public static ISettingsService Settings { get; set; } 

    public static IConfigService Config { get; set; }


}

