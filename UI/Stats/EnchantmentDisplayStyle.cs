using UnityEngine;

namespace OutwardEnchantmentsViewer.UI.Stats
{
    /// <summary>
    /// Centralized visual style values for vanilla enchantment rows.
    /// </summary>
    public static class EnchantmentDisplayStyle
    {
        // Available (owned) enchantment block.
        public static readonly Color AvailableNameColor = new Color(0.95f, 0.58f, 0.72f, 1f); // rose
        public static readonly Color AvailableLabelColor = Color.white;
        public static readonly Color AvailableTextColor = Color.white;

        // Unavailable (missing) enchantment block.
        public static readonly Color UnavailableNameColor = new Color(0.60f, 0.40f, 0.85f, 1f); // purple (as before)
        public static readonly Color UnavailableLabelColor = new Color(0.65f, 0.65f, 0.65f, 1f); // gray
        public static readonly Color UnavailableTextColor = new Color(0.75f, 0.75f, 0.75f, 1f);

        public static Color GetNameColor(bool owned) => owned ? AvailableNameColor : UnavailableNameColor;
        public static Color GetLabelColor(bool owned) => owned ? AvailableLabelColor : UnavailableLabelColor;
        public static Color GetTextColor(bool owned) => owned ? AvailableTextColor : UnavailableTextColor;
    }
}
