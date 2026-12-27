namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowEquipmentOwnedEnchantmentsDetailedOption : ConfigOption<bool>
    {
        public override string Section => "Equipment Descriptions";
        public override string Key => "ShowEquipmentOwnedEnchantmentsDetailed";
        public override bool DefaultValue => true;
        public override string Description => "Show owned equipment enchantments in greater detail?";
    }
}
