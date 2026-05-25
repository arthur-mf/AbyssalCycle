using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace AbyssalCycle
{
    [BepInPlugin(MyGuid, PluginName, VersionString)]
    [BepInDependency("com.snmodding.nautilus")]
    public class Plugin : BaseUnityPlugin
    {
        public const string MyGuid = "com.arthurpapagoin.abyssalcycle";
        public const string PluginName = "Abyssal Cycle";
        public const string VersionString = "0.1.0";

        internal static new ManualLogSource Logger;

        private static readonly Harmony Harmony = new Harmony(MyGuid);

        private void Awake()
        {
            Logger = base.Logger;
            Logger.LogInfo($"{PluginName} v{VersionString} loading...");

            Harmony.PatchAll();

            Logger.LogInfo($"{PluginName} loaded successfully.");
        }
    }
}
