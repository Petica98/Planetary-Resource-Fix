using HarmonyLib;
using System;
using Game.Info;
using Data;
using System.Collections.Generic;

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

            foreach (var row in __instance.ListRowResourcesData)
            {
                // Plugin.Log.LogInfo($"{row.ResourcesType}, {row.ResourcesType.ID}");
                ResourceDensities.TryGetValue(row.ResourcesType.ID, out double materialDensity);

                // This would be the wasted space/rock mines I think
                double cubicMeters = (double)(asteroidAmv * row.MiningFactor);

                // Mass(t) = AMV(m3) * Density / 1000 => then we do the divide by 1.000 for realistic-ish 
                row.Value = cubicMeters * materialDensity / 1000 / 1000;
                // Plugin.Log.LogInfo($"{row.ResourcesType.ToString()} {materialDensity} = {row.Value}");

            }
        }

        private static double GetAMV(double radius)
        {
            // AVM as found in Prescious and structural metals on asteroids - Jan-2023
            if (radius <= 5e5)
            {
                return 3.0 / 4.0 * Math.PI * Math.Pow(radius, 3);
            }

            return 3.0 / 4.0 * Math.PI * (Math.Pow(radius, 3) - Math.Pow(radius - 1200, 3));
        }

        // Estimated density of ingame resources in kg/m3, gasses get solid density
        private static readonly IReadOnlyDictionary<string, double> ResourceDensities = new Dictionary<string, double>
        {
            // taking weighted average density of 70% Aluminium, 10% Titanium & 20% Stainless Steel alloy
            ["id_resource_alloy"] = 3990,
            // RP-1 kerosine
            ["id_resource_fuel"] = 810,
            ["id_resource_co2"] = 1600,
            ["id_resource_glass"] = 2500,
            ["id_resource_hel3"] = 240,
            ["id_resource_hydrogen"] = 86,
            // a rough estimate, some are lighter, some are heavier
            ["id_resource_metal"] = 7000,
            ["id_resource_nitrogen"] = 1628.332994,
            // non-weighted avg of Neon/Argon/Krypton/Xenon & Radon
            ["id_resource_noblegas"] = 2500,
            ["id_resource_oxygen"] = 761.877619,
            // weighted avg on some dodgy science
            ["id_resource_raremetal"] = 4310,
            ["id_resource_silicon"] = 2329.6,
            ["id_resource_uran"] = 19100,
            ["id_resource_volatile"] = 2267,
            ["id_resource_water"] = 1000,

        };
    }
}
