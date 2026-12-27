using System;
using HarmonyLib;
using OutwardEnchantmentsViewer.Managers;
using SideLoader;

namespace OutwardEnchantmentsViewer.Patches.ItemDetailsDisplay
{
    [HarmonyPatch(typeof(global::ItemDetailsDisplay), "StartInit")]
    internal static class Patch_ItemDetailsDisplay_StartInit
    {
        [HarmonyPostfix]
        private static void Postfix(global::ItemDetailsDisplay __instance)
        {
            try
            {
                ItemDisplayManager.Instance.TryCreateSection(__instance);
            }
            catch (Exception e)
            {
                SL.Log($"{OutwardEnchantmentsViewer.PREFIX} ItemDetailsDisplay@StartInit error: {e.Message}");
            }
        }
    }
}
