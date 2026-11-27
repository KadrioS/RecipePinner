using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ValheimRecipePinner
{
    public class GatheringItemUI : MonoBehaviour
    {
        public Image Icon;
        public Text AmountText;
        public int LastHave = int.MinValue;
        public int LastRequired = int.MinValue;
        public bool LastComplete;
        public bool LastInInventory;
        public bool IsOverflow;
        public int LastOverflow;

        public void SetActive(bool active) => gameObject.SetActive(active);
    }

    public class GatheringListUI : MonoBehaviour
    {
        public RectTransform PanelRect;
        public Image BgImage;
        public bool HasInventoryBackground;
        public Image PlankInset;
        public Transform ItemListRoot;
        public Text HintText;
        public List<GatheringItemUI> ItemSlots = new List<GatheringItemUI>();

        private Coroutine _layoutCoroutine;

        public void SetActive(bool active) => gameObject.SetActive(active);

        public void RefreshLayout()
        {
            if (gameObject.activeInHierarchy)
            {
                if (_layoutCoroutine != null) StopCoroutine(_layoutCoroutine);
                _layoutCoroutine = StartCoroutine(FixLayout());
            }
        }

        private void OnDisable()
        {
            _layoutCoroutine = null;
        }

        private System.Collections.IEnumerator FixLayout()
        {
            yield return null;

            if (ItemListRoot != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(ItemListRoot as RectTransform);
            if (PanelRect != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRect);
        }

        /// <summary>
        /// Applies column configuration to the Gathering List grid.
        /// If configCols > 0: sets that column count and resizes panel width to fit.
        /// If configCols == 0: calculates column count from current panel width.
        /// </summary>
        public void ApplyColumns(int configCols)
        {
            if (ItemListRoot == null) return;
            GridLayoutGroup grid = ItemListRoot.GetComponent<GridLayoutGroup>();
            if (grid == null) return;

            VerticalLayoutGroup vlg = GetComponent<VerticalLayoutGroup>();
            float padH = vlg != null ? vlg.padding.left + vlg.padding.right : 22f;
            float cellW = grid.cellSize.x;
            float spaceW = grid.spacing.x;

            if (configCols > 0)
            {
                // Explicit: set column count and resize panel
                grid.constraintCount = configCols;
                float newWidth = configCols * (cellW + spaceW) - spaceW + padH;
                PanelRect.sizeDelta = new Vector2(newWidth, PanelRect.sizeDelta.y);
            }
            else
            {
                // Auto: calculate columns from current width
                float available = PanelRect.sizeDelta.x - padH;
                int cols = Mathf.Max(1, Mathf.FloorToInt((available + spaceW) / (cellW + spaceW)));
                grid.constraintCount = cols;
            }
        }

        /// <summary>
        /// How many columns fit a panel of the given width, at most maxCols. The last column may
        /// reach into the right padding, so a width a unit short of the full row keeps that column.
        /// </summary>
        public int ColumnsForWidth(float width, int maxCols)
        {
            if (ItemListRoot == null) return maxCols;
            GridLayoutGroup grid = ItemListRoot.GetComponent<GridLayoutGroup>();
            if (grid == null) return maxCols;

            VerticalLayoutGroup vlg = GetComponent<VerticalLayoutGroup>();
            float padLeft = vlg != null ? vlg.padding.left : 14f;
            float step = grid.cellSize.x + grid.spacing.x;
            if (step <= 0f) return maxCols;

            int cols = Mathf.FloorToInt((width - padLeft + grid.spacing.x) / step);
            return Mathf.Clamp(cols, 1, maxCols);
        }
    }

    public class GatheringItemData
    {
        public string ItemName;
        public Sprite Icon;
        public int TotalRequired;
        public int TotalHave;
        public bool IsComplete;
        public bool InInventory;
        public int Stamp;
        public List<PinnedResData> Alternatives;
    }
}
