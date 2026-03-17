using System.IO;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;
using USC_AP.Archipelago;
using USC_AP.Utils;

namespace USC_AP
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public static new ManualLogSource BepinLogger;

        public const string PluginGUID = "DawntoldStories.DanganronpaUltimateSummerCamp.ArchipelagoMod";
        public const string PluginName = "USC_AP";
        public const string PluginVersion = "0.0.1";

        public const string ModDisplayInfo = PluginName + " v" + PluginVersion;
        private const string APDisplayInfo = "Archipelago v" + ArchipelagoClient.APVersion;
        public static ArchipelagoClient ArchipelagoClient;
        
        private void Awake()
        {
            // Plugin startup logic
            BepinLogger = base.Logger;
            
            ArchipelagoClient = new ArchipelagoClient();
            ArchipelagoConsole.Awake();

            ArchipelagoConsole.LogMessage($"{ModDisplayInfo} loaded!");
            
            Logger.LogInfo($"MyPlugin is loaded!");
            HarmonyLib.Harmony harmony =
                new HarmonyLib.Harmony("DawntoldStories.DanganronpaUltimateSummerCamp.ArchipelagoMod");
            harmony.PatchAll();

            string data = DraEncoder.Decrypt(File.ReadAllText(Application.persistentDataPath + "\\SaveData.dat"));
            File.WriteAllText("./SaveData.json", data);

            if (!FileSystemWrapperBase<FileSystemWrapper>.Instance.IsExist("APGachaPullCount.Data"))
            {
                FileSystemWrapperBase<FileSystemWrapper>.Instance.SaveString("APGachaPullCount.Data", "0");
            }
        }
        
        private void OnGUI()
        {
            // show the mod is currently loaded in the corner
            GUI.Label(new Rect(16, 16, 300, 20), ModDisplayInfo);
            ArchipelagoConsole.OnGUI();

            string statusMessage;
            // show the Archipelago Version and whether we're connected or not
            if (ArchipelagoClient.Authenticated)
            {
                // if your game doesn't usually show the cursor this line may be necessary
                // Cursor.visible = false;

                statusMessage = " Status: Connected";
                GUI.Label(new Rect(16, 50, 300, 20), APDisplayInfo + statusMessage);
            }
            else
            {
                // if your game doesn't usually show the cursor this line may be necessary
                // Cursor.visible = true;

                statusMessage = " Status: Disconnected";
                GUI.Label(new Rect(16, 50, 300, 20), APDisplayInfo + statusMessage);
                GUI.Label(new Rect(16, 70, 150, 20), "Host: ");
                GUI.Label(new Rect(16, 90, 150, 20), "Player Name: ");
                GUI.Label(new Rect(16, 110, 150, 20), "Password: ");

                ArchipelagoClient.ServerData.Uri = GUI.TextField(new Rect(150, 70, 150, 20),
                    ArchipelagoClient.ServerData.Uri);
                ArchipelagoClient.ServerData.SlotName = GUI.TextField(new Rect(150, 90, 150, 20),
                    ArchipelagoClient.ServerData.SlotName);
                ArchipelagoClient.ServerData.Password = GUI.TextField(new Rect(150, 110, 150, 20),
                    ArchipelagoClient.ServerData.Password);

                // requires that the player at least puts *something* in the slot name
                if (GUI.Button(new Rect(16, 130, 100, 20), "Connect") &&
                    !ArchipelagoClient.ServerData.SlotName.IsNullOrWhiteSpace())
                {
                    ArchipelagoClient.Connect();
                }
            }
        }
    }
}