namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowAllAvailableEnchantmentsCountForEquipmentOption : ConfigOption<bool>
    {
        public override string Section => "Equipment Descriptions Header";
        public override string Key => "ShowAllAvailableEnchantmentsCountForEquipment";
        public override bool DefaultValue => true;
        public override string Description => "Show all available enchantments count for equipment?";
    }
}
