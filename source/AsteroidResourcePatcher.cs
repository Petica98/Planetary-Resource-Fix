using HarmonyLib;
using System;
using Game.Info;
using Data;
using Game.UI.Windows.Elements.ObjectInfoElements;

namespace PlanetaryResourceFix
{
    [HarmonyPatch(typeof(ObjectInfo), "ResourcesRandomization")]
    internal class AsteroidResourcePatcher
    {

        [HarmonyPostfix]
        private static void Postfix(ObjectInfo __instance)
        {

            if (__instance == null || __instance.objectTypes != EObjectTypes.Asteroid)
            {
                return;
            }

            double diameter = (double)__instance.NBody.GetObjectInfo().diameter;
            double asteroidAmv = GetAMV(diameter / 2 * 1000);
            var asteroidType = __instance.objectSubType;
            double asteroidMass = __instance.Mass;

            // Plugin.Log.LogInfo($"New Asteroid mass {asteroidMass}");
            // Plugin.Log.LogInfo($"New Asteroid radius {diameter / 2}km");
            // Plugin.Log.LogInfo($"New Asteroid type {asteroidType}");
            // Plugin.Log.LogInfo($"New Asteroid AMV {asteroidAmv}");
            Plugin.Log.LogInfo($"New Asteroid {__instance.name} with AMV of {asteroidAmv}");

            foreach (var row in __instance.ListRowResourcesData)
            {
                // Plugin.Log.LogInfo($"{row.ResourcesType}: {row.Value} x {row.MiningFactor}");
                row.Value = (double)(asteroidAmv * row.MiningFactor);
                // Plugin.Log.LogInfo($"{row.Value} {row.ResourcesType}");
            }
        }

        private static double GetAMV(double radius)
        {
            // AVM as found in Prescious and structural metals on asteroids - Jan-2023
            if (radius <= 5e5)
            {
                return 3.0 / 4.0 * Math.PI * Math.Pow(radius, 3);
            }

            return 3.0 / 4.0 * Math.PI *
                   (Math.Pow(radius, 3) - Math.Pow(radius - 1200, 3));
        }
    }
}