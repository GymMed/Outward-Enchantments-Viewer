namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowEquipmentEnchantmentsDescriptionsOption : ConfigOption<bool>
    {
        public override string Section => "Equipment Descriptions";
        public override string Key => "ShowEquipmentEnchantmentsDescriptions";
        public override bool DefaultValue => true;
        public override string Description => "Show enchantments for equipment?";
    }
}
