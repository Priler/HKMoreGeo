using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("com.priler.hkmoregeo", "HK More Geo", "1.0.1")]
public class HKMoreGeo : BaseUnityPlugin
{
    static float geoMultiplier = 10.0f;

    internal new static ManualLogSource Logger;
    private static string lastSceneName = "";

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo("Plugin loaded and initialized.");

        Harmony.CreateAndPatchAll(typeof(HKMoreGeo), null);
    }

    //[HarmonyPrefix]
    //[HarmonyPatch(typeof(HeroController), "Die")]
    //private static void DiePrefix(HeroController __instance)
    //{

    //}

    //[HarmonyPostfix]
    //[HarmonyPatch(typeof(HeroController), "FinishedEnteringScene")]
    //private static void FinishedEnteringScenePostfix(HeroController __instance, bool setHazardMarker, bool preventRunBob)
    //{
    //    HKMoreGeo.lastSceneName = GameManager.instance.sceneName;
    //}

    [HarmonyPrefix]
    [HarmonyPatch(typeof(HeroController), "AddGeo")]
    private static bool AddGeoPrefix(HeroController __instance, int amount)
    {
        //Logger.LogInfo("geoPool coins: " + __instance.playerData.geoPool);
        //Logger.LogInfo("Amount coins: " + amount);
        //Logger.LogInfo("GameManager.instance.sceneName: " + GameManager.instance.sceneName);
        //Logger.LogInfo("playerData.shadeScene: " + __instance.playerData.shadeScene);
        //if (amount == __instance.playerData.geoPool && GameManager.instance.sceneName == __instance.playerData.shadeScene)
        //    return true; // that's a ghost coins pickup, return to original method

        var newAmount = ((int)(amount * geoMultiplier));

        __instance.playerData.AddGeo(newAmount);
        __instance.geoCounter.AddGeo(newAmount);

        return false; // skil original
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(HeroController), "AddGeoQuietly")]
    private static bool AddGeoQuietlyPrefix(HeroController __instance, int amount)
    {
        //Logger.LogInfo("(quiet) geoPool coins: " + __instance.playerData.geoPool);
        //Logger.LogInfo("(quiet) Amount coins: " + amount);
        //Logger.LogInfo("(quiet) GameManager.instance.sceneName: " + GameManager.instance.sceneName);
        //Logger.LogInfo("(quiet) playerData.shadeScene: " + __instance.playerData.shadeScene);

        if (amount == __instance.playerData.geoPool && GameManager.instance.sceneName == __instance.playerData.shadeScene)
            return true; // that's a ghost coins pickup, return to original method

        __instance.playerData.AddGeo(((int)(amount * geoMultiplier)));

        return false; // skil original
    }
}