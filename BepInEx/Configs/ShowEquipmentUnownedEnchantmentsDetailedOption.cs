namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowEquipmentUnownedEnchantmentsDetailedOption : ConfigOption<bool>
    {
        public override string Section => "Equipment Descriptions";
        public override string Key => "ShowEquipmentUnownedEnchantmentsDetailed";
        public override bool DefaultValue => true;
        public override string Description => "Show unowned equipment enchantments in greater detail?";
    }
}
