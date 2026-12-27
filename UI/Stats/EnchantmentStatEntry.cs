using UnityEngine;

namespace OutwardEnchantmentsViewer.UI.Stats
{
    public enum EnchantmentStatEntryKind
    {
        Stat,
        NameHeader,
        DamageList
    }

    public sealed class EnchantmentStatEntry
    {
        public EnchantmentStatEntryKind Kind { get; set; } = EnchantmentStatEntryKind.Stat;
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = " ";
        public Sprite Icon { get; set; }
        public DamageList DamageList { get; set; }
        public bool IsProtection { get; set; }
        public bool DisplayPercent { get; set; }
        public Color? LabelColor { get; set; }

        public static EnchantmentStatEntry Stat(string label, string value, Sprite icon = null, Color? labelColor = null)
        {
            return new EnchantmentStatEntry
            {
                Kind = EnchantmentStatEntryKind.Stat,
                Label = label ?? string.Empty,
                Value = string.IsNullOrWhiteSpace(value) ? " " : value,
                Icon = icon,
                LabelColor = labelColor
            };
        }

        public static EnchantmentStatEntry NameHeader(string name, string status = " ", Color? labelColor = null)
        {
            return new EnchantmentStatEntry
            {
                Kind = EnchantmentStatEntryKind.NameHeader,
                Label = string.IsNullOrWhiteSpace(name) ? " " : name,
                Value = string.IsNullOrWhiteSpace(status) ? " " : status,
                LabelColor = labelColor
            };
        }

        public static EnchantmentStatEntry Damage(string label, DamageList list, bool isProtection = false, bool displayPercent = false, Color? labelColor = null)
        {
            return new EnchantmentStatEntry
            {
                Kind = EnchantmentStatEntryKind.DamageList,
                Label = string.IsNullOrWhiteSpace(label) ? "Damage" : label,
                DamageList = list,
                IsProtection = isProtection,
                DisplayPercent = displayPercent,
                LabelColor = labelColor
            };
        }
    }
}
