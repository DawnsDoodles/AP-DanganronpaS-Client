using System.Collections.Generic;
using DraVending;
using HarmonyLib;
using USC_AP;

[HarmonyPatch(typeof(DraVending.DraGachaMachineSystem), methodName:"DrowCard")]


public class DrowCardPatch
{
    [HarmonyPostfix]
    public static void Postfix(List<Reward> __result)
    {
        Plugin.BepinLogger.LogInfo("DrowCardPatch Postfix");
        int count = int.Parse(FileSystemWrapperBase<FileSystemWrapper>.Instance.LoadString("APPullGachaCount.data"));
        int numitems = __result.Count;
        for (int i = 0; i < numitems; i++)
        {
            Plugin.ArchipelagoClient.SendLocationCheck(count + i);
        }
        count += numitems;
        FileSystemWrapperBase<FileSystemWrapper>.Instance.SaveString("APPullGachaCount.data", count.ToString());
    }
}





//DraVending.DraGachaMachineSystem __instance