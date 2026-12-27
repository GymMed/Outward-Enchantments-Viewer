using System;
using HarmonyLib;
using OutwardEnchantmentsViewer.Managers;
using SideLoader;

namespace OutwardEnchantmentsViewer.Patches.ItemDetailsDisplay
{
    [HarmonyPatch(typeof(global::ItemDetailsDisplay), "RefreshDetails")]
    internal static class Patch_ItemDetailsDisplay_RefreshDetails
    {
        [HarmonyPostfix]
        private static void Postfix(global::ItemDetailsDisplay __instance)
        {
            try
            {
                string scene = SceneManagerHelper.ActiveSceneName;
                if (scene == "LowMemory_TransitionScene" || scene == "MainMenu_Empty")
                    return;

                Item item = __instance.itemDisplay?.RefItem;
                ItemDisplayManager.Instance.ShowOriginalDescription(__instance);

                CharacterInventory inventory = __instance.LocalCharacter?.Inventory;
                if (!inventory)
                {
                    return;
                }

                if (OutwardEnchantmentsViewer.ConfigSettings.ShowDescriptionsOnlyForInventory.Value &&
                    item != null && item.m_lastParentItemContainer != null && item.m_lastParentItemContainer is MerchantPouch)
                {
                    ItemDisplayManager.Instance.HideDescription(__instance);
                    ItemDisplayManager.Instance.HideDisabledDescription(__instance);
                    ItemDisplayManager.Instance.HideVanillaStatRows(__instance);
                    return;
                }

                switch (item)
                {
                    case Equipment equipment:
                        {
                            if (!OutwardEnchantmentsViewer.ConfigSettings.ShowEquipmentEnchantmentsDescriptions.Value || item.IsNonEnchantable)
                            {
                                ItemDisplayManager.Instance.HideDescription(__instance);
                                ItemDisplayManager.Instance.HideDisabledDescription(__instance);
                                ItemDisplayManager.Instance.HideVanillaStatRows(__instance);
                                return;
                            }

                            ItemDescriptionsManager.Instance.SetEquipmentsEnchantmentsDescription(item, inventory, __instance);
                            break;
                        }
                    case EnchantmentRecipeItem enchantmentRecipeItem:
                        {
                            if (!OutwardEnchantmentsViewer.ConfigSettings.ShowEnchantmentDescriptions.Value)
                            {
                                ItemDisplayManager.Instance.HideDescription(__instance);
                                ItemDisplayManager.Instance.HideDisabledDescription(__instance);
                                ItemDisplayManager.Instance.HideVanillaStatRows(__instance);
                                return;
                            }

                            ItemDescriptionsManager.Instance.SetEnchantmentsDescription(enchantmentRecipeItem, inventory, __instance);
                            ItemDisplayManager.Instance.HideDisabledDescription(__instance);
                            ItemDisplayManager.Instance.HideVanillaStatRows(__instance);
                            break;
                        }
                    default:
                        {
                            ItemDisplayManager.Instance.HideDescription(__instance);
                            ItemDisplayManager.Instance.HideDisabledDescription(__instance);
                            ItemDisplayManager.Instance.HideVanillaStatRows(__instance);
                            return;
                        }
                }
            }
            catch (Exception e)
            {
                SL.Log($"{OutwardEnchantmentsViewer.PREFIX} ItemDetailsDisplay@RefreshDetails error: {e.Message}");
            }
        }
    }
}
