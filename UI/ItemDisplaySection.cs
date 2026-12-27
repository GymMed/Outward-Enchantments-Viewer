using OutwardEnchantmentsViewer.Utility.Enums;
using OutwardEnchantmentsViewer.Utility.Helpers;
using SideLoader;
using UnityEngine;
using UnityEngine.UI;
using OutwardEnchantmentsViewer.UI.Stats;
using System.Collections.Generic;

namespace OutwardEnchantmentsViewer.UI
{
    public class ItemDisplaySection
    {
        Transform _separator;
        Transform _description;
        Transform _disabledDescription;

        Transform _originalSeparator;
        Transform _originalDescription;

        Text _descriptionText;
        Text _disabledDescriptionText;
        Row _headerRow;
        EquipmentEnchantmentRowsRenderer _rowsRenderer;

        public ItemDisplaySection(ItemDetailsDisplay itemDetailsDisplay)
        {
            CreateSection(itemDetailsDisplay);
            HideDescription();
            HideVanillaStatRows();
        }

        public Transform Separator { get => _separator; set => _separator = value; }
        public Transform Description { get => _description; set => _description = value; }
        public Text DescriptionText { get => _descriptionText; set => _descriptionText = value; }
        public Text DisabledDescriptionText { get => _disabledDescriptionText; set => _disabledDescriptionText = value; }
        public Row HeaderRow { get => _headerRow; set => _headerRow = value; }
        public Transform OriginalSeparator { get => _originalSeparator; set => _originalSeparator = value; }
        public Transform OriginalDescription { get => _originalDescription; set => _originalDescription = value; }
        public Transform DisabledDescription { get => _disabledDescription; set => _disabledDescription = value; }

        public void ShowDescription()
        {
            Separator.gameObject.SetActive(true);
            Description.gameObject.SetActive(true);
            HeaderRow.GameObject.SetActive(true);
        }

        public void HideDescription()
        {
            Separator.gameObject.SetActive(false);
            Description.gameObject.SetActive(false);
            HeaderRow.GameObject.SetActive(false);
            HideVanillaStatRows();
        }

        public void ShowDisabledDescription()
        {
            DisabledDescription.gameObject.SetActive(true);
        }

        public void HideDisabledDescription()
        {
            DisabledDescription.gameObject.SetActive(false);
        }

        public void ShowEnabledDescription()
        {
            Description.gameObject.SetActive(true);
        }

        public void HideEnabledDescription()
        {
            Description.gameObject.SetActive(false);
        }

        public void ShowOriginalDescription()
        {
            OriginalSeparator.gameObject.SetActive(true);
            OriginalDescription.gameObject.SetActive(true);
        }

        public void HideOriginalDescription()
        {
            OriginalSeparator.gameObject.SetActive(false);
            OriginalDescription.gameObject.SetActive(false);
        }

        public void SetHeaderText(string leftText = null, string rightText = null)
        {
            if (HeaderRow == null)
                return;

            if (leftText != null)
                HeaderRow.ChangeLeftText(leftText);
            if (rightText != null)
                HeaderRow.ChangeRightText(rightText);
        }

        public void SetDescriptiontext(string text)
        {
            if (!DescriptionText)
                return;

            DescriptionText.text = text;

            if (string.IsNullOrWhiteSpace(text))
                HideEnabledDescription();
            else
                ShowEnabledDescription();
        }

        public void SetDisabledDescriptiontext(string text)
        {
            if (!DisabledDescriptionText)
                return;

            DisabledDescriptionText.text = text;

            if (string.IsNullOrWhiteSpace(text))
                HideDisabledDescription();
            else
                ShowDisabledDescription();
        }

        public void ShowVanillaStatRows(IReadOnlyList<EnchantmentDisplayItem> items)
        {
            if (_rowsRenderer == null)
                return;

            _rowsRenderer.Show(items, Description);
        }

        public void HideVanillaStatRows()
        {
            _rowsRenderer?.Hide();
        }

        private void CreateSection(ItemDetailsDisplay itemDetailsDisplay)
        {
            Transform itemDescriptionUI = itemDetailsDisplay.transform.Find("ItemDetails/Stats/Scroll View/Viewport");
            if (!itemDescriptionUI)
                return;

            OriginalSeparator = itemDescriptionUI.Find("Content/Separator");
            OriginalDescription = itemDescriptionUI.Find("Content/Description");

            if (!OriginalSeparator || !OriginalDescription)
                return;

            Separator = UnityEngine.Object.Instantiate(OriginalSeparator, OriginalSeparator.parent);

            Row.TextFont = OriginalDescription.Find("lblDescription")?.GetComponent<Text>()?.font;
            HeaderRow = new Row(OriginalSeparator.parent);

            Description = UnityEngine.Object.Instantiate(OriginalDescription, OriginalDescription.parent);
            DisabledDescription = UnityEngine.Object.Instantiate(OriginalDescription, OriginalDescription.parent);

            Separator.name = "gymmed-Separator";
            Description.name = "gymmed-Description";
            DisabledDescription.name = "gymmed-Disabled-Description";
            HeaderRow.GameObject.SetActive(false);

            Transform textTransform = Description.Find("lblDescription");
            Transform disabledTextTransform = DisabledDescription.Find("lblDescription");
            if (!textTransform || !disabledTextTransform)
                return;

            DescriptionText = textTransform.GetComponent<Text>();
            DisabledDescriptionText = disabledTextTransform.GetComponent<Text>();
            DisabledDescriptionText.color = StatColorExtensions.GetColor(StatColor.Disabled);

            RectTransform contentRoot = itemDescriptionUI.Find("Content") as RectTransform;
            _rowsRenderer = new EquipmentEnchantmentRowsRenderer(itemDetailsDisplay, contentRoot, OriginalDescription);
        }
    }
}
