namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public sealed class ShowDescriptionsOnlyForInventoryOption : ConfigOption<bool>
    {
        public override string Section => "Show Descriptions in Panels";
        public override string Key => "ShowDescriptionsOnlyForInventory";
        public override bool DefaultValue => false;
        public override string Description => "Show descriptions only for items in inventory?";
    }
}
