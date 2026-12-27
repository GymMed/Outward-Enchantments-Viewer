using OutwardEnchantmentsViewer.Enchantments;
using OutwardEnchantmentsViewer.UI.Stats;
using System.Collections.Generic;
using System.Text;

namespace OutwardEnchantmentsViewer.Utility.Helpers
{
    public sealed class EquipmentEnchantmentRowsResult
    {
        public List<EnchantmentDisplayItem> Items { get; } = new List<EnchantmentDisplayItem>();
    }

    public static class EnchantmentStatRowsBuilder
    {
        public static EquipmentEnchantmentRowsResult BuildForEquipmentEnchantmentsDetailed(
            List<EnchantmentRecipeDetailedData> owned,
            List<EnchantmentRecipe> missing,
            Equipment equipment,
            bool showMissing)
        {
            var result = new EquipmentEnchantmentRowsResult();
            bool firstBlock = true;

            foreach (EnchantmentRecipeDetailedData data in owned)
            {
                AddEnchantmentBlock(result.Items, data.Data.item, data.Data.enchantmentRecipe, equipment, data.Count, true, ref firstBlock);
            }

            if (showMissing)
            {
                foreach (EnchantmentRecipe recipe in missing)
                {
                    AddEnchantmentBlock(result.Items, null, recipe, equipment, 1, false, ref firstBlock);
                }
            }

            return result;
        }

        private static void AddEnchantmentBlock(List<EnchantmentDisplayItem> items, EnchantmentRecipeItem recipeItem, EnchantmentRecipe recipe, Equipment equipment, int count, bool owned, ref bool firstBlock)
        {
            if (recipe == null)
                return;

            Enchantment enchantment = ResourcesPrefabManager.Instance.GetEnchantmentPrefab(recipe.RecipeID);
            if (enchantment == null)
                return;

            string name = ResolveEnchantmentDisplayName(recipeItem, enchantment);

            if (!firstBlock)
            {
                items.Add(EnchantmentDisplayItem.SpacerItem());
            }
            firstBlock = false;

            string nameLabel = count > 1 ? $"{name} x{count}" : name;
            UnityEngine.Color nameColor = EnchantmentDisplayStyle.GetNameColor(owned);
            UnityEngine.Color labelColor = EnchantmentDisplayStyle.GetLabelColor(owned);
            UnityEngine.Color textColor = EnchantmentDisplayStyle.GetTextColor(owned);

            items.Add(EnchantmentDisplayItem.RowItem(EnchantmentStatEntry.NameHeader(nameLabel, " ", nameColor)));

            BuildEnchantmentContent(items, enchantment, equipment, labelColor, textColor);
        }

        private static string ResolveEnchantmentDisplayName(EnchantmentRecipeItem recipeItem, Enchantment enchantment)
        {
            // Vanilla mode: always show enchantment name (same for owned/missing).
            if (enchantment != null && !string.IsNullOrWhiteSpace(enchantment.Name))
                return enchantment.Name;

            if (recipeItem != null && !string.IsNullOrWhiteSpace(recipeItem.Name))
                return recipeItem.Name;

            return "Enchantment";
        }

        private static void BuildEnchantmentContent(List<EnchantmentDisplayItem> items, Enchantment enchantment, Equipment equipment, UnityEngine.Color labelColor, UnityEngine.Color textColor)
        {
            int before = items.Count;

            // Vanilla-style rows (icons/labels/signed values). No formula text.
            EnchantmentVanillaRowFactory.AddDamageBonusRow(items, enchantment, equipment, labelColor);
            EnchantmentVanillaRowFactory.AddDamageModifierRow(items, enchantment, labelColor);
            EnchantmentVanillaRowFactory.AddStatModificationRows(items, enchantment, labelColor);
            EnchantmentVanillaRowFactory.AddElementalResistanceRow(items, enchantment, labelColor);
            EnchantmentVanillaRowFactory.AddGlobalStatusResistanceRow(items, enchantment, labelColor);

            // Keep remaining details (effects/descriptions/fallbacks) as full-width text.
            StringBuilder textBuilder = new StringBuilder();
            AppendTextBlock(textBuilder, GetEffectsText(enchantment, equipment));

            bool hasContent = items.Count > before || textBuilder.Length > 0;
            string previousInput = hasContent ? "has_content" : string.Empty;
            AppendTextBlock(textBuilder, ItemEnchantmentInformationHelper.GetAdditionalDescriptions(equipment, enchantment, previousInput, false));

            if (textBuilder.Length > 0)
            {
                AddText(items, textBuilder.ToString(), textColor);
            }
        }

        private static string GetEffectsText(Enchantment enchantment, Equipment equipment)
        {
            if (equipment is Weapon weapon)
            {
                DamageList weaponStats = weapon.Stats != null ? weapon.Stats.BaseDamage : null;
                return ItemEnchantmentInformationHelper.GetEffectsDescription(enchantment, weaponStats);
            }

            if (equipment is Armor armor)
            {
                ArmorBaseData baseData = armor.m_baseData;
                if (armor.m_baseData == null)
                {
                    baseData = Global.Instance.WeaponBaseStats.GetArmorData(armor.EquipSlot, armor.Class);
                }

                if (baseData != null && baseData.DamageReduction != null)
                {
                    DamageList damageReductions = new DamageList(baseData.DamageReduction.ToArray());
                    return ItemEnchantmentInformationHelper.GetEffectsDescription(enchantment, damageReductions);
                }
            }

            return ItemEnchantmentInformationHelper.GetEffectsDescription(enchantment);
        }

        private static void AppendTextBlock(StringBuilder builder, string text)
        {
            if (builder == null || string.IsNullOrWhiteSpace(text))
                return;

            string normalized = text.TrimEnd('\r', '\n');
            if (string.IsNullOrWhiteSpace(normalized))
                return;

            if (builder.Length > 0)
            {
                builder.Append('\n');
            }

            builder.Append(normalized);
        }

        private static void AddText(List<EnchantmentDisplayItem> items, string text, UnityEngine.Color? textColor = null)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            string normalized = text.TrimEnd('\r', '\n');
            if (string.IsNullOrWhiteSpace(normalized))
                return;

            // Add a little breathing room before text blocks in vanilla mode.
            if (items.Count > 0 && items[items.Count - 1].Kind != EnchantmentDisplayItemKind.Spacer)
            {
                items.Add(EnchantmentDisplayItem.SpacerItem());
            }

            items.Add(EnchantmentDisplayItem.TextItem(normalized, textColor));
        }
    }
}
