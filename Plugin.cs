using BepInEx;
using BepInEx.Logging;
using PhotographedEvents.Abilities;

namespace PhotographedEvents {
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    [BepInDependency("cyantist.inscryption.api")]

    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log { get; set; }

        public void Awake() {
            Log = Logger;
            SigilTransfer.AddAbility();
            Log.LogInfo("Coded with <3 | by StillRinny");
        }
    }
    
    public static class PluginInfo {
        public const string PLUGIN_GUID = "Stillrinny.Inscryption.PhotographedEvents";
        
        internal const string ABILITY_GUID = "PhotographedEvents";

        public const string PLUGIN_NAME = "Photographed Events C# Backend";
        
        public const string PLUGIN_VERSION = "1.0.0";
    }
}