namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public enum EquipmentEnchantmentDisplayMode
    {
        DetailedText,
        VanillaStatRows
    }

    public sealed class EquipmentEnchantmentDisplayModeOption : ConfigOption<EquipmentEnchantmentDisplayMode>
    {
        public override string Section => "Equipment Descriptions";
        public override string Key => "EquipmentEnchantmentDisplayMode";
        public override EquipmentEnchantmentDisplayMode DefaultValue => EquipmentEnchantmentDisplayMode.VanillaStatRows;
        public override string Description => "How equipment enchantment stats are displayed: DetailedText shows calculated base=>final text; VanillaStatRows shows game-style stat rows/icons.";
    }
}
