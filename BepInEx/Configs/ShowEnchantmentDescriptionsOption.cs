namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowEnchantmentDescriptionsOption : ConfigOption<bool>
    {
        public override string Section => "Enchantments Descriptions";
        public override string Key => "ShowEnchantmentDescriptions";
        public override bool DefaultValue => true;
        public override string Description => "Show detailed descriptions for enchantments?";
    }
}
