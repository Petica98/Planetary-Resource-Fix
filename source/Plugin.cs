using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

[BepInPlugin("petica.planetaryresourcefix", "Planetary Resource Fix", "1.2.4")]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log;

    private void Awake()
    {
        Log = Logger;
        var harmony = new Harmony("petica.planetaryresourcefix.asteroids");
        harmony.PatchAll(typeof(Plugin).Assembly);

        Log.LogInfo("Asteroid resource patch loaded.");
    }

}