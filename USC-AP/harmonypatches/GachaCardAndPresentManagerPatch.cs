using HarmonyLib;
using USC_AP;

[HarmonyPatch(typeof(GachaCardAndPresentManager), "DoInit")]


public class GachaCardAndPresentManagerPatch
{
    [HarmonyPrefix]
    public static void Prefix(GachaCardAndPresentManager __instance)
    {
        Plugin.BepinLogger.LogInfo("DoInit Prefix");
    }
}

//Doesn't appear to do what I thought it did, leaving it here in case its useful elsewhere.