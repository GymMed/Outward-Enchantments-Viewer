namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowMissingEnchantmentsForEquipmentOption : ConfigOption<bool>
    {
        public override string Section => "Equipment Descriptions Body";
        public override string Key => "ShowMissingEnchantmentsForEquipment";
        public override bool DefaultValue => true;
        public override string Description => "Show missing enchantments for equipment?";
    }
}
