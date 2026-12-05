using BepInEx.Configuration;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ValheimRecipePinner
{
    /// <summary>
    /// One "icon + amount" cell on a My Pins row's materials strip. The amount is rich text, so
    /// the colours the HUD already computes carry over unchanged.
    /// </summary>
    public class MyPinMaterialUI : MonoBehaviour
    {
        public Image Icon;
        public Text AmountText;
    }

    public class MyPinItemUI : MonoBehaviour
    {
        public Image Icon;
        public Transform IconRoot;  // HorizontalLayoutGroup root for group multi-icons

        /// <summary>Parent of the materials strip drawn under the name. Hidden when empty.</summary>
        public Transform MaterialsRoot;

        /// <summary>The strip's LayoutElement; its height grows to fit a station badge.</summary>
        public LayoutElement MaterialsLayout;

        /// <summary>The strip's second line, for the cells the first line cannot hold. Hidden when empty.</summary>
        public Transform MaterialsLine2;

        /// <summary>The second line's LayoutElement.</summary>
        public LayoutElement MaterialsLine2Layout;

        /// <summary>Lines 3 and later of the strip, created on demand, hidden when unused.</summary>
        public List<Transform> ExtraLines = new List<Transform>();

        /// <summary>The LayoutElement of each entry of ExtraLines, at the same index.</summary>
        public List<LayoutElement> ExtraLineLayouts = new List<LayoutElement>();

        /// <summary>Pooled cells for that strip. Grown on demand, surplus deactivated, never destroyed.</summary>
        public List<MyPinMaterialUI> MaterialCells = new List<MyPinMaterialUI>();

        /// <summary>The row's outer vertical layout. Cached so the refresh never looks it up.</summary>
        public VerticalLayoutGroup RowLayout;

        /// <summary>The horizontal layout holding the icon, name, count and buttons.</summary>
        public HorizontalLayoutGroup TopRowLayout;

        /// <summary>The row's own LayoutElement, whose minHeight both methods below drive.</summary>
        public LayoutElement RowHeight;

        public Text NameText;
        public Text CountText;
        public StationBadgeUI Badge;
        public Button DeleteButton;
        public Button PlusButton;
        public Button MinusButton;
        public Button ExpandButton;
        public Text ExpandButtonText;
        /// <summary>The four edges of the frame drawn around an expanded group. Built hidden.</summary>
        public RectTransform BorderTop;
        public RectTransform BorderBottom;
        public RectTransform BorderLeft;
        public RectTransform BorderRight;
        public Button DisbandButton;
        public Toggle SelectToggle;

        /// <summary>
        /// The recipe key (PinnedRecipes key) for individual pins,
        /// or the group name (PinGroups key) for group items.
        /// </summary>
        public string RecipeKey;

        /// <summary>
        /// True if this item represents a group pin.
        /// </summary>
        public bool IsGroupItem;

        /// <summary>
        /// True if this item is a sub-item inside an expanded group dropdown.
        /// </summary>
        public bool IsSubItem;

        /// <summary>
        /// The parent group name if this is a sub-item.
        /// </summary>
        public string ParentGroupName;

        public void SetActive(bool active) => gameObject.SetActive(active);

        /// <summary>
        /// Height the materials strip adds to a row that has one. Read rather than stored, so the
        /// setting takes effect on the next refresh without the row caching a stale number.
        /// </summary>
        public static float MaterialsStripHeight
        {
            get
            {
                ConfigEntry<float> configured = RecipePinnerPlugin.MaterialStripHeight;
                return (configured == null) ? 24f : configured.Value;
            }
        }

        /// <summary>
        /// Shows or hides the materials strip and its second line, and sizes the row for them. Call
        /// this AFTER SetSubItemStyle, which sets the base height this adds to, and after the cells
        /// have been placed on their lines and the station badge applied: the first line, which
        /// holds the badge, grows to a shown badge's icon.
        /// </summary>
        public void SetMaterialsVisible(bool visible, int lineCount)
        {
            if (MaterialsRoot != null && MaterialsRoot.gameObject.activeSelf != visible)
                MaterialsRoot.gameObject.SetActive(visible);

            bool showSecond = visible && lineCount > 1;
            if (MaterialsLine2 != null && MaterialsLine2.gameObject.activeSelf != showSecond)
                MaterialsLine2.gameObject.SetActive(showSecond);

            float secondHeight = MaterialsStripHeight;
            float firstHeight = secondHeight;
            if (Badge != null && Badge.gameObject.activeSelf)
                firstHeight = Mathf.Max(secondHeight, Badge.IconSize);

            if (MaterialsLayout != null)
            {
                MaterialsLayout.minHeight = firstHeight;
                MaterialsLayout.preferredHeight = firstHeight;
            }

            if (MaterialsLine2Layout != null)
            {
                MaterialsLine2Layout.minHeight = secondHeight;
                MaterialsLine2Layout.preferredHeight = secondHeight;
            }

            int extraShown = 0;
            for (int i = 0; i < ExtraLines.Count; i++)
            {
                bool showExtra = visible && lineCount > i + 2;
                if (showExtra) extraShown++;

                if (ExtraLines[i] != null && ExtraLines[i].gameObject.activeSelf != showExtra)
                    ExtraLines[i].gameObject.SetActive(showExtra);

                if (ExtraLineLayouts[i] != null)
                {
                    ExtraLineLayouts[i].minHeight = secondHeight;
                    ExtraLineLayouts[i].preferredHeight = secondHeight;
                }
            }

            if (RowHeight != null)
                RowHeight.minHeight = (IsSubItem ? 32f : 38f)
                    + (visible ? firstHeight : 0f)
                    + (showSecond ? secondHeight : 0f)
                    + extraShown * secondHeight;
        }

        /// <summary>
        /// Applies sub-item visual style: indented, smaller text, lighter background.
        /// </summary>
        public void SetSubItemStyle(bool isSubItem)
        {
            IsSubItem = isSubItem;

            // The outer layout owns the row's padding now; the top strip sits inside it.
            if (RowLayout != null)
                RowLayout.padding = isSubItem
                    ? new RectOffset(6, 6, 2, 2)
                    : new RectOffset(6, 6, 4, 4);

            var le = GetComponent<LayoutElement>();
            if (le != null)
                le.minHeight = isSubItem ? 32 : 38;

            if (NameText != null)
                NameText.fontSize = isSubItem ? 13 : 15;

            if (CountText != null)
                CountText.fontSize = isSubItem ? 13 : 15;

            var bg = GetComponent<Image>();
            if (bg != null)
                bg.color = isSubItem
                    ? new Color(0.15f, 0.15f, 0.15f, 0.3f)
                    : new Color(0, 0, 0, 0.25f);
        }

        /// <summary>
        /// Shows this row's share of the frame around an expanded group: the group row has the top
        /// edge, the last row the bottom edge, every row of the block the sides. The sides reach 2
        /// units into the list's 4-unit gap on each open end, so neighbouring rows' sides meet.
        /// </summary>
        public void SetGroupBorder(bool inBlock, bool top, bool bottom)
        {
            SetBorderEdge(BorderTop, inBlock && top);
            SetBorderEdge(BorderBottom, inBlock && bottom);
            SetBorderEdge(BorderLeft, inBlock);
            SetBorderEdge(BorderRight, inBlock);
            if (!inBlock) return;

            float yMin = bottom ? 0f : -2f;
            float yMax = top ? 0f : 2f;
            if (BorderLeft != null)
            {
                BorderLeft.offsetMin = new Vector2(1f, yMin);
                BorderLeft.offsetMax = new Vector2(3f, yMax);
            }
            if (BorderRight != null)
            {
                BorderRight.offsetMin = new Vector2(-3f, yMin);
                BorderRight.offsetMax = new Vector2(-1f, yMax);
            }
        }

        private static void SetBorderEdge(RectTransform edge, bool shown)
        {
            if (edge != null && edge.gameObject.activeSelf != shown)
                edge.gameObject.SetActive(shown);
        }

        /// <summary>
        /// Shows or hides the selection toggle (used in grouping mode).
        /// </summary>
        public void SetSelectionMode(bool selectionMode)
        {
            if (SelectToggle != null)
            {
                SelectToggle.gameObject.SetActive(selectionMode && !IsGroupItem && !IsSubItem);
                if (!selectionMode)
                    SelectToggle.isOn = false;
            }

            // Hide +/- and X buttons during selection mode (but don't force-show them;
            // RefreshMyPinsList manages minus visibility based on count)
            if (DeleteButton != null && selectionMode) DeleteButton.gameObject.SetActive(false);
            if (PlusButton != null && selectionMode) PlusButton.gameObject.SetActive(false);
            if (MinusButton != null && selectionMode) MinusButton.gameObject.SetActive(false);

            // Hide expand and disband buttons during selection mode
            if (ExpandButton != null && IsGroupItem)
                ExpandButton.gameObject.SetActive(!selectionMode);
            if (DisbandButton != null && IsGroupItem)
                DisbandButton.gameObject.SetActive(!selectionMode);
        }
    }
}