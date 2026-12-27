using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace OutwardEnchantmentsViewer.UI.Stats
{
    /// <summary>
    /// Renders enchantment display items using game UI objects (vanilla row icons/values + full-width text).
    /// </summary>
    public sealed class EquipmentEnchantmentRowsRenderer
    {
        private readonly RectTransform _contentRoot;
        private readonly Transform _rowTemplate;
        private readonly Transform _textTemplate;
        private readonly RectTransform _holder;
        private readonly List<ItemDetailRowDisplay> _rows = new List<ItemDetailRowDisplay>();
        private readonly List<Text> _rowLabelTexts = new List<Text>();
        private readonly List<GameObject> _textBlocks = new List<GameObject>();
        private readonly List<GameObject> _spacers = new List<GameObject>();

        public bool IsValid => _contentRoot != null && _rowTemplate != null && _holder != null;

        public EquipmentEnchantmentRowsRenderer(ItemDetailsDisplay display, RectTransform contentRoot, Transform textTemplate)
        {
            _contentRoot = contentRoot;
            _rowTemplate = ResolveRowTemplate(display);
            _textTemplate = textTemplate;

            if (_contentRoot == null || _rowTemplate == null)
            {
                return;
            }

            GameObject holderObject = new GameObject("gymmed-EnchantmentStats", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            holderObject.transform.SetParent(_contentRoot, false);
            _holder = holderObject.GetComponent<RectTransform>();

            VerticalLayoutGroup layout = holderObject.GetComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.spacing = 2f;
            layout.padding = new RectOffset(0, 0, 0, 0);

            ContentSizeFitter fitter = holderObject.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _holder.gameObject.SetActive(false);
        }

        public void Show(IReadOnlyList<EnchantmentDisplayItem> items, Transform placeAfter)
        {
            if (!IsValid || items == null || items.Count == 0)
            {
                Hide();
                return;
            }

            int siblingIndex = placeAfter != null ? placeAfter.GetSiblingIndex() + 1 : _contentRoot.childCount;
            _holder.SetSiblingIndex(siblingIndex);
            _holder.gameObject.SetActive(true);

            int rowIndex = 0;
            int textIndex = 0;
            int spacerIndex = 0;

            for (int i = 0; i < items.Count; i++)
            {
                EnchantmentDisplayItem item = items[i];
                if (item == null)
                    continue;

                switch (item.Kind)
                {
                    case EnchantmentDisplayItemKind.Row:
                        if (item.Row == null) break;
                        ItemDetailRowDisplay row = GetOrCreateRow(rowIndex);
                        if (row == null) { rowIndex++; break; }
                        PrepareRow(row);
                        ApplyEntry(row, item.Row);
                        ApplyRowStyle(rowIndex, item.Row);
                        rowIndex++;
                        row.transform.SetAsLastSibling();
                        break;
                    case EnchantmentDisplayItemKind.Text:
                        if (string.IsNullOrWhiteSpace(item.Text)) break;
                        GameObject textObj = GetOrCreateTextBlock(textIndex++);
                        if (textObj == null) break;
                        SetTextBlock(textObj, item.Text, item.TextColor);
                        textObj.transform.SetAsLastSibling();
                        break;
                    case EnchantmentDisplayItemKind.Spacer:
                        GameObject spacer = GetOrCreateSpacer(spacerIndex++);
                        if (spacer == null) break;
                        spacer.SetActive(true);
                        spacer.transform.SetAsLastSibling();
                        break;
                }
            }

            HideUnusedRows(rowIndex);
            HideUnusedObjects(_textBlocks, textIndex);
            HideUnusedObjects(_spacers, spacerIndex);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_holder);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentRoot);
        }

        public void Hide()
        {
            HideUnusedRows(0);
            HideUnusedObjects(_textBlocks, 0);
            HideUnusedObjects(_spacers, 0);

            if (_holder != null)
                _holder.gameObject.SetActive(false);
        }

        private static void HideUnusedObjects(List<GameObject> objects, int usedCount)
        {
            for (int i = usedCount; i < objects.Count; i++)
            {
                if (objects[i] != null)
                    objects[i].SetActive(false);
            }
        }

        private void HideUnusedRows(int usedCount)
        {
            for (int i = usedCount; i < _rows.Count; i++)
            {
                HideRow(_rows[i]);
            }
        }

        private static void HideRow(ItemDetailRowDisplay row)
        {
            if (row == null)
                return;
            if (row.IsDisplayed)
                row.Hide();
            else if (row.gameObject.activeSelf)
                row.gameObject.SetActive(false);
        }

        private static void PrepareRow(ItemDetailRowDisplay row)
        {
            if (!row.gameObject.activeSelf)
                row.gameObject.SetActive(true);
            if (!row.IsDisplayed)
                row.Show();
        }

        private ItemDetailRowDisplay GetOrCreateRow(int index)
        {
            while (_rows.Count <= index)
            {
                Transform clone = UnityEngine.Object.Instantiate(_rowTemplate, _holder);
                clone.name = "gymmed-EnchantmentRow" + _rows.Count;
                clone.ResetLocal(true);

                ItemDetailRowDisplay row = clone.GetComponent<ItemDetailRowDisplay>();
                if (row == null)
                {
                    clone.gameObject.SetActive(false);
                    _rows.Add(null);
                    _rowLabelTexts.Add(null);
                    continue;
                }

                row.gameObject.SetActive(false);
                _rows.Add(row);

                Text labelText = clone.Find("Label/lblDataName")?.GetComponent<Text>();
                _rowLabelTexts.Add(labelText);
            }

            return _rows[index];
        }

        private GameObject GetOrCreateTextBlock(int index)
        {
            if (_textTemplate == null)
                return null;

            while (_textBlocks.Count <= index)
            {
                Transform clone = UnityEngine.Object.Instantiate(_textTemplate, _holder);
                clone.name = "gymmed-EnchantmentText" + _textBlocks.Count;
                clone.ResetLocal(true);
                _textBlocks.Add(clone.gameObject);
            }

            return _textBlocks[index];
        }

        private GameObject GetOrCreateSpacer(int index)
        {
            while (_spacers.Count <= index)
            {
                var go = new GameObject("gymmed-EnchantmentSpacer" + _spacers.Count, typeof(RectTransform), typeof(LayoutElement));
                go.transform.SetParent(_holder, false);
                LayoutElement le = go.GetComponent<LayoutElement>();
                le.minHeight = 6f;
                le.preferredHeight = 6f;
                _spacers.Add(go);
            }

            return _spacers[index];
        }

        private static void SetTextBlock(GameObject textObject, string text, Color? color)
        {
            textObject.SetActive(true);
            Text label = textObject.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.text = text.TrimEnd();
                label.color = color ?? EnchantmentDisplayStyle.AvailableTextColor;
            }
        }

        private void ApplyRowStyle(int rowIndex, EnchantmentStatEntry entry)
        {
            if (rowIndex < 0 || rowIndex >= _rowLabelTexts.Count)
                return;

            Text labelText = _rowLabelTexts[rowIndex];
            if (labelText == null)
                return;

            labelText.color = entry != null && entry.LabelColor.HasValue
                ? entry.LabelColor.Value
                : EnchantmentDisplayStyle.AvailableLabelColor;
        }

        private static void ApplyEntry(ItemDetailRowDisplay row, EnchantmentStatEntry entry)
        {
            try
            {
                if (entry == null)
                    return;

                // ItemDetailRowDisplay: left = label, right = value/damage list.
                string left = string.IsNullOrWhiteSpace(entry.Label) ? " " : entry.Label.TrimEnd();
                string right = string.IsNullOrWhiteSpace(entry.Value) ? " " : entry.Value;

                switch (entry.Kind)
                {
                    case EnchantmentStatEntryKind.DamageList:
                        if (entry.DamageList != null)
                        {
                            row.SetInfo(left, entry.DamageList, entry.IsProtection, entry.DisplayPercent);
                        }
                        else
                        {
                            row.SetInfo(left, right, entry.Icon);
                        }
                        break;
                    default:
                        row.SetInfo(left, right, entry.Icon);
                        break;
                }
            }
            catch (Exception ex)
            {
                SideLoader.SL.Log($"{OutwardEnchantmentsViewer.PREFIX} EquipmentEnchantmentRowsRenderer@ApplyEntry failed '{entry?.Label}': {ex.Message}");
            }
        }

        private static Transform ResolveRowTemplate(ItemDetailsDisplay display)
        {
            try
            {
                if (display != null)
                {
                    Transform prefab = Traverse.Create(display).Field<Transform>("ItemDetailRowPrefab").Value;
                    if (prefab != null)
                        return prefab;

                    Transform detailHolder = Traverse.Create(display).Field<Transform>("m_detailHolder").Value;
                    if (detailHolder != null)
                    {
                        ItemDetailRowDisplay existing = detailHolder.GetComponentInChildren<ItemDetailRowDisplay>(true);
                        if (existing != null)
                            return existing.transform;
                    }
                }
            }
            catch
            {
            }

            return null;
        }
    }
}
