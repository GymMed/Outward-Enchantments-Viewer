using OutwardEnchantmentsViewer.UI.Stats;
using System;
using System.Collections.Generic;

namespace OutwardEnchantmentsViewer.Utility.Helpers
{
    /// <summary>
    /// Builds vanilla-style enchantment display rows (game labels/icons/value formatting).
    /// Used by the VanillaStatRows display mode; keeps formatting rules in one place.
    /// </summary>
    internal static class EnchantmentVanillaRowFactory
    {
        public static void AddDamageBonusRow(List<EnchantmentDisplayItem> items, Enchantment enchantment, Equipment equipment, UnityEngine.Color? labelColor = null)
        {
            if (items == null || enchantment == null)
                return;

            DamageList delta = BuildDamageBonusList(enchantment, equipment);
            if (delta == null || delta.Count < 1)
                return;

            bool displayPercent = !(equipment is Weapon);
            items.Add(EnchantmentDisplayItem.RowItem(
                EnchantmentStatEntry.Damage(
                    EnchantmentVanillaStatMapper.GetDamageLabel(),
                    delta,
                    false,
                    displayPercent,
                    labelColor)));
        }

        public static void AddDamageModifierRow(List<EnchantmentDisplayItem> items, Enchantment enchantment, UnityEngine.Color? labelColor = null)
        {
            if (items == null || enchantment == null || enchantment.DamageModifier == null || enchantment.DamageModifier.Count < 1)
                return;

            items.Add(EnchantmentDisplayItem.RowItem(
                EnchantmentStatEntry.Damage(
                    EnchantmentVanillaStatMapper.GetDamageModifierLabel(),
                    enchantment.DamageModifier,
                    false,
                    true,
                    labelColor)));
        }

        public static void AddElementalResistanceRow(List<EnchantmentDisplayItem> items, Enchantment enchantment, UnityEngine.Color? labelColor = null)
        {
            if (items == null || enchantment == null || enchantment.ElementalResistances == null || enchantment.ElementalResistances.Count < 1)
                return;

            DamageList delta = EnchantmentVanillaStatMapper.BuildDamageList(enchantment.ElementalResistances.List, d => d.Damage);
            if (delta.Count < 1)
                return;

            // User requested percent display when values are percentages.
            items.Add(EnchantmentDisplayItem.RowItem(
                EnchantmentStatEntry.Damage(
                    EnchantmentVanillaStatMapper.GetDamageResistanceLabel(),
                    delta,
                    false,
                    true,
                    labelColor)));
        }

        public static void AddStatModificationRows(List<EnchantmentDisplayItem> items, Enchantment enchantment, UnityEngine.Color? labelColor = null)
        {
            if (items == null || enchantment == null || enchantment.StatModifications == null)
                return;

            foreach (Enchantment.StatModification stat in enchantment.StatModifications.statModifications)
            {
                if (stat == null)
                    continue;

                string label = EnchantmentVanillaStatMapper.GetStatLabel(stat.Name);
                string value = EnchantmentVanillaStatMapper.FormatStatDelta(stat);
                UnityEngine.Sprite icon = EnchantmentVanillaStatMapper.GetStatIcon(stat.Name);
                items.Add(EnchantmentDisplayItem.RowItem(EnchantmentStatEntry.Stat(label, value, icon, labelColor)));
            }
        }

        public static void AddGlobalStatusResistanceRow(List<EnchantmentDisplayItem> items, Enchantment enchantment, UnityEngine.Color? labelColor = null)
        {
            if (items == null || enchantment == null || enchantment.GlobalStatusResistance == 0f)
                return;

            // Game displays this as a raw value row.
            items.Add(EnchantmentDisplayItem.RowItem(
                EnchantmentStatEntry.Stat(
                    EnchantmentVanillaStatMapper.GetStatusResistanceLabel(),
                    EnchantmentVanillaStatMapper.FormatSignedNumber(enchantment.GlobalStatusResistance),
                    null,
                    labelColor)));
        }

        private static DamageList BuildDamageBonusList(Enchantment enchantment, Equipment equipment)
        {
            var list = new DamageList();

            // Additional damages are converted from source damage into a bonus damage type.
            if (enchantment.AdditionalDamages != null)
            {
                foreach (Enchantment.AdditionalDamage additionalDamage in enchantment.AdditionalDamages)
                {
                    if (additionalDamage.ConversionRatio == 0f)
                        continue;

                    float sourceDamage = GetSourceDamage(equipment, additionalDamage.SourceDamageType);
                    float convertedDamage = sourceDamage * additionalDamage.ConversionRatio;
                    if (Math.Abs(convertedDamage) < 0.001f)
                        continue;

                    list.Add(new DamageType(additionalDamage.BonusDamageType, convertedDamage));
                }
            }

            if (enchantment.DamageBonus != null)
            {
                foreach (DamageType damage in enchantment.DamageBonus.List)
                {
                    if (damage == null)
                        continue;
                    list.Add(new DamageType(damage.Type, damage.Damage));
                }
            }

            return list;
        }

        private static float GetSourceDamage(Equipment equipment, DamageType.Types type)
        {
            if (equipment is Weapon weapon)
            {
                try
                {
                    return ItemEnchantmentInformationHelper.GetDamageOfType(type, weapon);
                }
                catch
                {
                    try
                    {
                        if (weapon.Stats != null && weapon.Stats.BaseDamage != null)
                        {
                            DamageType dt = weapon.Stats.BaseDamage[type];
                            return dt != null ? dt.Damage : 0f;
                        }
                    }
                    catch { }
                    return 0f;
                }
            }

            if (equipment != null && equipment.Stats != null)
            {
                return equipment.Stats.GetDamageAttack(type);
            }

            return 0f;
        }
    }
}
