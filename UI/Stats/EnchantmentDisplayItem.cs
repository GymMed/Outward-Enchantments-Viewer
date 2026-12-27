namespace OutwardEnchantmentsViewer.UI.Stats
{
    public enum EnchantmentDisplayItemKind
    {
        Row,
        Text,
        Spacer
    }

    public sealed class EnchantmentDisplayItem
    {
        public EnchantmentDisplayItemKind Kind { get; private set; }
        public EnchantmentStatEntry Row { get; private set; }
        public string Text { get; private set; }
        public UnityEngine.Color? TextColor { get; private set; }

        public static EnchantmentDisplayItem RowItem(EnchantmentStatEntry row)
        {
            return new EnchantmentDisplayItem { Kind = EnchantmentDisplayItemKind.Row, Row = row };
        }

        public static EnchantmentDisplayItem TextItem(string text, UnityEngine.Color? textColor = null)
        {
            return new EnchantmentDisplayItem { Kind = EnchantmentDisplayItemKind.Text, Text = text ?? string.Empty, TextColor = textColor };
        }

        public static EnchantmentDisplayItem SpacerItem()
        {
            return new EnchantmentDisplayItem { Kind = EnchantmentDisplayItemKind.Spacer };
        }
    }
}
