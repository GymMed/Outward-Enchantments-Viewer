using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace OutwardEnchantmentsViewer.Utility.Helpers
{
    internal static class EnchantmentVanillaStatMapper
    {
        public static string GetStatLabel(Enchantment.Stat stat)
        {
            string key;
            switch (stat)
            {
                case Enchantment.Stat.Weight: key = "ItemStat_Weight"; break;
                case Enchantment.Stat.Durability: key = "ItemStat_Durability"; break;
                case Enchantment.Stat.ManaCostReduction: key = "ItemStat_ManaCost"; break;
                case Enchantment.Stat.StaminaCostReduction: key = "ItemStat_StaminaCost"; break;
                case Enchantment.Stat.CooldownReduction: key = "ItemStat_CooldownReduction"; break;
                case Enchantment.Stat.MovementSpeed: key = "ItemStat_MovementPenalty"; break;
                case Enchantment.Stat.AttackSpeed: key = "ItemStat_AttackSpeed"; break;
                case Enchantment.Stat.Impact: key = "ItemStat_Impact"; break;
                case Enchantment.Stat.StabilityRegen: key = "CharacterStat_StabilityRegen"; break;
                case Enchantment.Stat.HealthRegen: key = "CharacterStat_HealthRegen"; break;
                case Enchantment.Stat.ManaRegen: key = "CharacterStat_ManaRegen"; break;
                case Enchantment.Stat.Protection: key = "CharacterStat_Defense_Protection"; break;
                case Enchantment.Stat.CorruptionResistance: key = "ItemStat_CorruptionResistance"; break;
                case Enchantment.Stat.FoodDepletionRate: key = "CharacterStat_FoodEfficiency"; break;
                case Enchantment.Stat.DrinkDepletionRate: key = "CharacterStat_DrinkEfficiency"; break;
                case Enchantment.Stat.SleepDepletionRate: key = "CharacterStat_SleepEfficiency"; break;
                case Enchantment.Stat.PouchCapacity: key = "ItemStat_PouchCapacity"; break;
                case Enchantment.Stat.ImpactResistance: key = "CharacterStat_Defense_ImpactResistance"; break;
                case Enchantment.Stat.HeatProtection: key = "ItemStat_HeatProtection"; break;
                case Enchantment.Stat.ColdProtection: key = "ItemStat_ColdProtection"; break;
                case Enchantment.Stat.Barrier: key = "ItemStat_Barrier"; break;
                default:
                    return Regex.Replace(stat.ToString(), "(?<!^)([A-Z])", " $1");
            }

            return Localize(key, Regex.Replace(stat.ToString(), "(?<!^)([A-Z])", " $1"));
        }

        public static string GetDamageLabel()
        {
            return Localize("ItemStat_Damage", "Damage");
        }

        public static string GetDamageModifierLabel()
        {
            return Localize("ItemStat_DamageModifier", "Damage Modifier");
        }

        public static string GetDamageResistanceLabel()
        {
            return Localize("ItemStat_DamageResistance", "Damage Resistance");
        }

        public static string GetDamageProtectionLabel()
        {
            return Localize("ItemStat_DamageProtection", "Damage Protection");
        }

        public static string GetStatusResistanceLabel()
        {
            return Localize("ItemStat_StatusResist", "Status Resistance");
        }

        public static string FormatStatDelta(Enchantment.StatModification stat)
        {
            if (stat == null)
                return string.Empty;

            float value = stat.Value;
            // Match vanilla display behavior for cooldown reduction sign.
            if (stat.Name == Enchantment.Stat.CooldownReduction)
            {
                value = -value;
            }

            string text = value > 0f ? "+" + FormatNumber(value) : FormatNumber(value);
            if (stat.Type == Enchantment.StatModification.BonusType.Modifier)
            {
                text += "%";
            }

            // Vanilla shows mana/stamina cost reduction as reduced cost.
            if (stat.Name == Enchantment.Stat.ManaCostReduction || stat.Name == Enchantment.Stat.StaminaCostReduction)
            {
                text = text.Replace("+", "-");
                if (!text.StartsWith("-") && value != 0f)
                {
                    text = "-" + text;
                }
            }

            return text;
        }

        public static string FormatSignedNumber(float value)
        {
            return value > 0f ? "+" + FormatNumber(value) : FormatNumber(value);
        }

        public static string FormatSignedPercent(float value)
        {
            string text = FormatSignedNumber(value);
            if (!text.EndsWith("%"))
                text += "%";
            return text;
        }

        public static DamageList BuildDamageList(IEnumerable<DamageType> source, Func<DamageType, float> valueSelector)
        {
            var list = new DamageList();
            if (source == null)
                return list;

            foreach (DamageType damage in source)
            {
                if (damage == null)
                    continue;

                list.Add(new DamageType(damage.Type, valueSelector(damage)));
            }

            return list;
        }

        public static UnityEngine.Sprite GetStatIcon(Enchantment.Stat stat)
        {
            try
            {
                switch (stat)
                {
                    case Enchantment.Stat.Barrier:
                        return UIUtilities.BarrierProtIcon;
                    case Enchantment.Stat.Protection:
                        // Game asset name uses "Phyisical" typo.
                        return UIUtilities.PhyisicalProtectionIcon;
                    default:
                        return null;
                }
            }
            catch
            {
                return null;
            }
        }

        private static string Localize(string key, string fallback)
        {
            try
            {
                if (LocalizationManager.Instance != null)
                {
                    string localized = LocalizationManager.Instance.GetLoc(key);
                    if (!string.IsNullOrWhiteSpace(localized))
                        return localized;
                }
            }
            catch
            {
            }

            return fallback;
        }

        private static string FormatNumber(float value)
        {
            float rounded = (float)Math.Round(value, 2);
            if (Math.Abs(rounded - Math.Round(rounded)) < 0.001f)
                return ((int)Math.Round(rounded)).ToString();
            return rounded.ToString("0.##");
        }
    }
}
