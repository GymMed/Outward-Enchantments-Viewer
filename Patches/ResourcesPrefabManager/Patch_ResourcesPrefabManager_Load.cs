using HarmonyLib;
using OutwardEnchantmentsViewer.Managers;

namespace OutwardEnchantmentsViewer.Patches.ResourcesPrefabManager
{
    [HarmonyPatch(typeof(global::ResourcesPrefabManager), nameof(global::ResourcesPrefabManager.Load))]
    internal static class Patch_ResourcesPrefabManager_Load
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            CustomEnchantmentsManager.Instance.LoadPlayerCustomEnchantmentsDescriptions();
        }
    }
}
