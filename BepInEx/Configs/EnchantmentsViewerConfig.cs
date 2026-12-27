using BepInEx.Configuration;

namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class EnchantmentsViewerConfig
    {
        public ShowEnchantmentDescriptionsOption ShowEnchantmentDescriptions { get; } = new ShowEnchantmentDescriptionsOption();
        public ShowEquipmentEnchantmentsDescriptionsOption ShowEquipmentEnchantmentsDescriptions { get; } = new ShowEquipmentEnchantmentsDescriptionsOption();
        public ShowAllAvailableEnchantmentsCountForEquipmentOption ShowAllAvailableEnchantmentsCountForEquipment { get; } = new ShowAllAvailableEnchantmentsCountForEquipmentOption();
        public ShowMissingEnchantmentsForEquipmentOption ShowMissingEnchantmentsForEquipment { get; } = new ShowMissingEnchantmentsForEquipmentOption();
        public ShowDescriptionsOnlyForInventoryOption ShowDescriptionsOnlyForInventory { get; } = new ShowDescriptionsOnlyForInventoryOption();
        public ShowEquipmentOwnedEnchantmentsDetailedOption ShowEquipmentOwnedEnchantmentsDetailed { get; } = new ShowEquipmentOwnedEnchantmentsDetailedOption();
        public ShowEquipmentUnownedEnchantmentsDetailedOption ShowEquipmentUnownedEnchantmentsDetailed { get; } = new ShowEquipmentUnownedEnchantmentsDetailedOption();
        public ShowEnchantmentEquipmentTypeInShopOption ShowEnchantmentEquipmentTypeInShop { get; } = new ShowEnchantmentEquipmentTypeInShopOption();
        public EquipmentEnchantmentDisplayModeOption EquipmentEnchantmentDisplayMode { get; } = new EquipmentEnchantmentDisplayModeOption();

        public void Bind(ConfigFile config)
        {
            ShowEnchantmentDescriptions.Bind(config);
            ShowEquipmentEnchantmentsDescriptions.Bind(config);
            ShowAllAvailableEnchantmentsCountForEquipment.Bind(config);
            ShowMissingEnchantmentsForEquipment.Bind(config);
            ShowDescriptionsOnlyForInventory.Bind(config);
            ShowEquipmentOwnedEnchantmentsDetailed.Bind(config);
            ShowEquipmentUnownedEnchantmentsDetailed.Bind(config);
            ShowEnchantmentEquipmentTypeInShop.Bind(config);
            EquipmentEnchantmentDisplayMode.Bind(config);
        }
    }
}
