namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowEnchantmentEquipmentTypeInShopOption : ConfigOption<bool>
    {
        public override string Section => "Enchantments Descriptions";
        public override string Key => "ShowEnchantmentEquipmentTypeInShop";
        public override bool DefaultValue => true;
        public override string Description => "Show in shop enchantment with equipment type?";
    }
}
