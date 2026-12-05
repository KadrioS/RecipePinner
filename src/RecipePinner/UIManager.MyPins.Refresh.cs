using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ValheimRecipePinner
{
    public partial class UIManager
    {
        // Allocated once and cleared per refresh. A fresh dictionary here would be garbage on
        // every selection click, and this panel refreshes from more than a dozen handlers.
        private readonly Dictionary<string, PinnedRecipeData> _reusablePinLookup = new Dictionary<string, PinnedRecipeData>();

        public void RefreshMyPinsList()
        {
            if (_myPinsPanel == null || !_myPinsPanel.gameObject.activeSelf) return;

            var recipeMgr = RecipePinnerPlugin.Instance?.RecipeMgr;
            if (recipeMgr == null) return;

            // The HUD cache holds every pin, not just the page being drawn, so it is the right
            // source for a panel that lists them all. Keyed by the pin key rather than the
            // recipe's own name: a name two recipes share carries a "#N" ordinal that the name
            // alone would lose.
            _reusablePinLookup.Clear();
            foreach (var cached in recipeMgr.CachedPins)
            {
                if (cached == null || cached.IsGroup) continue;
                if (string.IsNullOrEmpty(cached.PinKey)) continue;
                _reusablePinLookup[cached.PinKey] = cached;
            }

            Player amountPlayer = Player.m_localPlayer;
            if (amountPlayer != null)
                RefreshInventoryCounts(amountPlayer.GetInventory());

            // Synced on every refresh, whoever called it, or the next frame sees a change and refreshes again.
            _lastKnownPinCount = recipeMgr.PinnedRecipes.Count;
            _lastKnownGroupCount = recipeMgr.PinGroups.Count;
            _lastKnownInvSignature = _invCountsSignature;
            _lastKnownContainerSignature = RecipePinnerPlugin.Instance.ContainerMgr?.CacheSignature ?? 0;

            ContainerScanner amountContainers = RecipePinnerPlugin.Instance.ContainerMgr;

            List<MyPinDisplayItem> displayItems = new List<MyPinDisplayItem>();

            // Group claims are subtracted so only excess copies appear as individual rows.
            Dictionary<string, int> groupClaimCounts = new Dictionary<string, int>();
            foreach (var grp in recipeMgr.PinGroups.Values)
            {
                foreach (string mk in grp.MemberRecipeKeys)
                {
                    int memberClaim = grp.MemberCounts.TryGetValue(mk, out int mc) ? mc : 1;
                    if (groupClaimCounts.ContainsKey(mk))
                        groupClaimCounts[mk] += memberClaim;
                    else
                        groupClaimCounts[mk] = memberClaim;
                }
            }

            Dictionary<string, MyPinDisplayItem> groupDisplayItems = new Dictionary<string, MyPinDisplayItem>();
            foreach (var grpKvp in recipeMgr.PinGroups)
            {
                PinGroupData grp = grpKvp.Value;
                groupDisplayItems[grpKvp.Key] = new MyPinDisplayItem
                {
                    Key = grp.GroupName,
                    DisplayName = grp.GroupName,
                    Icon = null,
                    Count = grp.MemberRecipeKeys.Count,
                    IsGroup = true,
                    GroupData = grp
                };
            }

            // Build display items in the same order as the HUD cache.
            foreach (string entry in recipeMgr.GetDisplayPinOrder())
            {
                if (entry.StartsWith("GROUP:"))
                {
                    // Groups cannot be selected for a new group, so hide them entirely while
                    // selection mode is active instead of showing rows that do nothing.
                    if (_isSelectionMode) continue;

                    string groupName = entry.Substring(6);
                    if (groupDisplayItems.TryGetValue(groupName, out MyPinDisplayItem gdi))
                    {
                        displayItems.Add(gdi);

                        if (_expandedGroups.Contains(groupName) && gdi.GroupData != null)
                        {
                            foreach (string memberKey in gdi.GroupData.MemberRecipeKeys)
                            {
                                int memberCount = gdi.GroupData.MemberCounts.TryGetValue(memberKey, out int mc) ? mc : 1;

                                string memberName = memberKey;
                                Sprite memberIcon = null;
                                PinnedRecipeData memberData = null;

                                foreach (var candidate in gdi.GroupData.MemberPins)
                                {
                                    if (candidate == null) continue;

                                    // By pin key: a "#N" ordinal is in the key, not in the recipe's name.
                                    if (candidate.PinKey == memberKey)
                                    {
                                        memberData = candidate;
                                        break;
                                    }
                                }

                                if (memberData != null)
                                {
                                    if (string.IsNullOrEmpty(memberData.CachedHeader))
                                    {
                                        memberName = memberKey;
                                    }
                                    else
                                    {
                                        memberName = memberData.CachedHeader;
                                        string countPrefix = memberCount + "x ";
                                        if (memberName.StartsWith(countPrefix))
                                            memberName = memberName.Substring(countPrefix.Length);

                                        // CachedHeader is built for the HUD, which leaves the
                                        // route off. My Pins has the width to spell it out.
                                        memberName += RecipeManager.BuildUpgradeRouteSuffix(memberKey);
                                    }

                                    memberIcon = memberData.Icon;
                                }
                                else
                                {
                                    Recipe memberRecipe = recipeMgr.GetRecipeByName(memberKey);
                                    if (memberRecipe != null && memberRecipe.m_item != null && memberRecipe.m_item.m_itemData != null)
                                    {
                                        memberIcon = memberRecipe.m_item.m_itemData.GetIcon();
                                        string rawToken = memberRecipe.m_item.m_itemData.m_shared != null ? memberRecipe.m_item.m_itemData.m_shared.m_name : null;
                                        if (Localization.instance != null && !string.IsNullOrEmpty(rawToken))
                                            memberName = Localization.instance.Localize(rawToken)
                                                + PinKey.BuildUpgradeLevelSuffix(memberKey)
                                                + RecipeManager.BuildUpgradeRouteSuffix(memberKey);

                                        if (memberRecipe.m_amount > 1) memberName += $" (x{memberRecipe.m_amount})";
                                    }
                                    else
                                    {
                                        foreach (var cached in recipeMgr.CachedPins)
                                        {
                                            if (!cached.IsGroup && cached.RecipeRef != null && cached.RecipeRef.name == memberKey)
                                            {
                                                memberName = cached.CachedHeader + RecipeManager.BuildUpgradeRouteSuffix(memberKey);
                                                memberIcon = cached.Icon;
                                                break;
                                            }
                                        }
                                    }
                                }

                                displayItems.Add(new MyPinDisplayItem
                                {
                                    Key = memberKey,
                                    DisplayName = memberName,
                                    Icon = memberIcon,
                                    Count = memberCount,
                                    IsGroup = false,
                                    IsSubItem = true,
                                    ParentGroupName = groupName,
                                    GroupData = null,
                                    Resources = GetStripResources(memberData),
                                    BadgePin = memberData
                                });

                                if (memberData != null)
                                    RefreshResourceAmountStrings(memberData, amountContainers);

                                // The HUD shares this object, so a changed colour must mark it for redraw there too.
                                if (memberData != null && RecipePinnerPlugin.ShowStationRequirement.Value
                                    && StationBadge.RefreshState(memberData))
                                    memberData.IsDirty = true;
                            }
                        }
                    }
                    continue;
                }

                if (!recipeMgr.PinnedRecipes.TryGetValue(entry, out int individualCount)) continue;

                if (groupClaimCounts.TryGetValue(entry, out int claims))
                {
                    individualCount = individualCount - claims;
                    if (individualCount <= 0) continue; // No excess, skip
                }

                string displayName = entry;
                Sprite icon = null;

                Recipe recipe = recipeMgr.GetRecipeByName(entry);
                if (recipe != null && recipe.m_item != null && recipe.m_item.m_itemData != null)
                {
                    icon = recipe.m_item.m_itemData.GetIcon();
                    string rawToken = recipe.m_item.m_itemData.m_shared != null ? recipe.m_item.m_itemData.m_shared.m_name : null;

                    // The upgrade level and its route live in the key, not in the item name, so
                    // two upgrade pins of one item would otherwise draw as identical rows. The HUD
                    // shows only the level; here there is width for the route as well.
                    if (Localization.instance != null && !string.IsNullOrEmpty(rawToken))
                        displayName = Localization.instance.Localize(rawToken)
                            + PinKey.BuildUpgradeLevelSuffix(entry)
                            + RecipeManager.BuildUpgradeRouteSuffix(entry);

                    // Same suffix the HUD uses, so a 1x and a 5x recipe of the same item are
                    // not two identical-looking rows.
                    if (recipe.m_amount > 1) displayName += $" (x{recipe.m_amount})";
                }
                else
                {
                    PinnedRecipeData cachedRow;
                    if (_reusablePinLookup.TryGetValue(entry, out cachedRow) && cachedRow != null)
                    {
                        // CachedHeader is the HUD's and leads with the count, which this row
                        // shows on its own.
                        displayName = cachedRow.CachedHeader ?? entry;
                        string countPrefix = individualCount + "x ";
                        if (displayName.StartsWith(countPrefix))
                            displayName = displayName.Substring(countPrefix.Length);

                        displayName += RecipeManager.BuildUpgradeRouteSuffix(entry);
                        icon = cachedRow.Icon;
                    }
                }

                PinnedRecipeData rowPinData;
                if (!_reusablePinLookup.TryGetValue(entry, out rowPinData)) rowPinData = null;
                if (rowPinData != null)
                    RefreshResourceAmountStrings(rowPinData, amountContainers);
                if (rowPinData != null && RecipePinnerPlugin.ShowStationRequirement.Value
                    && StationBadge.RefreshState(rowPinData))
                    rowPinData.IsDirty = true;

                displayItems.Add(new MyPinDisplayItem
                {
                    Key = entry,
                    DisplayName = displayName,
                    Icon = icon,
                    Count = individualCount,
                    IsGroup = false,
                    IsSubItem = false,
                    ParentGroupName = null,
                    GroupData = null,
                    Resources = GetStripResources(rowPinData),
                    BadgePin = rowPinData
                });
            }

            // Pool rows are only added; extra rows are hidden and reset below.
            while (_myPinsPanel.PinItems.Count < displayItems.Count)
            {
                MyPinItemUI newItem = UIBuilder.CreateMyPinItem(_myPinsPanel.PinListRoot, _cachedFont);
                _myPinsPanel.PinItems.Add(newItem);
                DebugLogger.Log($"Created pool item #{_myPinsPanel.PinItems.Count} under {_myPinsPanel.PinListRoot.name}");
            }

            for (int i = 0; i < _myPinsPanel.PinItems.Count; i++)
            {
                MyPinItemUI slot = _myPinsPanel.PinItems[i];

                if (i < displayItems.Count)
                {
                    var data = displayItems[i];
                    if (!slot.gameObject.activeSelf) slot.SetActive(true);

                    slot.RecipeKey = data.Key;
                    slot.IsGroupItem = data.IsGroup;
                    slot.IsSubItem = data.IsSubItem;
                    slot.ParentGroupName = data.ParentGroupName;

                    slot.SetSubItemStyle(data.IsSubItem);

                    // An expanded group and its member rows share one frame; the last row of the block closes it.
                    bool nextIsMember = i + 1 < displayItems.Count && displayItems[i + 1].IsSubItem;
                    bool groupOpen = data.IsGroup && _expandedGroups.Contains(data.Key);
                    slot.SetGroupBorder(groupOpen || data.IsSubItem, groupOpen, !nextIsMember);

                    if (slot.NameText != null)
                        slot.NameText.text = data.DisplayName;

                    if (slot.CountText != null)
                    {
                        if (data.IsGroup)
                            slot.CountText.text = $"({data.Count})";
                        else
                            slot.CountText.text = data.Count > 1 ? $"x{data.Count}" : "";
                    }

                    // Fully reset dynamic icon children to prevent stale group/normal visuals.
                    if (slot.IconRoot != null)
                    {
                        for (int c = slot.IconRoot.childCount - 1; c >= 0; c--)
                        {
                            GameObject child = slot.IconRoot.GetChild(c).gameObject;
                            if (child.name == "Icon")
                                continue;
                            Object.Destroy(child);
                        }

                        LayoutElement iconRootLe = slot.IconRoot.GetComponent<LayoutElement>();
                        if (iconRootLe != null)
                        {
                            iconRootLe.minWidth = 30;
                            iconRootLe.preferredWidth = 30;
                            iconRootLe.minHeight = 30;
                            iconRootLe.preferredHeight = 30;
                        }
                    }

                    if (data.IsGroup && data.GroupData != null)
                    {
                        if (slot.Icon != null) slot.Icon.gameObject.SetActive(false);
                        var (widget, countTxt) = UIBuilder.CreateGroupIconWidget(slot.IconRoot, _cachedFont, 30);
                        countTxt.text = data.GroupData.MemberRecipeKeys.Count.ToString();
                    }
                    else
                    {
                        if (slot.Icon != null)
                        {
                            slot.Icon.gameObject.SetActive(data.Icon != null);
                            slot.Icon.sprite = data.Icon;
                        }
                    }

                    // Cells are pooled per row: grown once, hidden when surplus, never destroyed.
                    // A group row passes null Resources on purpose and ends up with no strip.
                    int matCount = (data.Resources != null) ? data.Resources.Count : 0;

                    if (slot.MaterialsRoot != null)
                    {
                        for (int m = slot.MaterialCells.Count; m < matCount; m++)
                            slot.MaterialCells.Add(UIBuilder.CreateMyPinMaterialCell(slot.MaterialsRoot, _cachedFont));

                        for (int m = 0; m < slot.MaterialCells.Count; m++)
                        {
                            MyPinMaterialUI cell = slot.MaterialCells[m];
                            if (cell == null) continue;

                            if (m < matCount)
                            {
                                PinnedResData res = data.Resources[m];
                                if (!cell.gameObject.activeSelf) cell.gameObject.SetActive(true);
                                if (cell.Icon != null) cell.Icon.sprite = res.Icon;
                                if (cell.AmountText != null) cell.AmountText.text = res.CachedAmountString ?? "";
                            }
                            else if (cell.gameObject.activeSelf)
                            {
                                cell.gameObject.SetActive(false);
                            }
                        }
                    }

                    if (slot.Badge != null)
                    {
                        int badgeFontSize = (slot.NameText != null) ? slot.NameText.fontSize : 15;
                        slot.Badge.Apply(data.BadgePin, badgeFontSize);
                    }

                    int lineCount = PlaceMaterialCells(slot, matCount);
                    slot.SetMaterialsVisible(matCount > 0, lineCount);

                    string capturedKey = data.Key;
                    string capturedName = data.DisplayName;
                    bool capturedIsGroup = data.IsGroup;
                    bool capturedIsSubItem = data.IsSubItem;
                    string capturedParent = data.ParentGroupName;
                    int capturedCount = data.Count;

                    if (slot.ExpandButton != null)
                    {
                        slot.ExpandButton.gameObject.SetActive(capturedIsGroup);
                        if (capturedIsGroup)
                        {
                            bool isExpanded = _expandedGroups.Contains(capturedKey);
                            if (slot.ExpandButtonText != null)
                                slot.ExpandButtonText.text = isExpanded ? "\u25BC" : "\u25BA"; // ▼ or ►

                            slot.ExpandButton.onClick.RemoveAllListeners();
                            slot.ExpandButton.onClick.AddListener(() => OnExpandToggle(capturedKey));
                            slot.ExpandButton.onClick.AddListener(UIBuilder.PlayButtonSFX);
                        }
                    }

                    if (slot.DisbandButton != null)
                    {
                        slot.DisbandButton.gameObject.SetActive(capturedIsGroup);
                        if (capturedIsGroup)
                        {
                            slot.DisbandButton.onClick.RemoveAllListeners();
                            slot.DisbandButton.onClick.AddListener(() => OnDisbandGroup(capturedKey, capturedName));
                            slot.DisbandButton.onClick.AddListener(UIBuilder.PlayButtonSFX);
                        }
                    }

                    if (slot.DeleteButton != null)
                    {
                        slot.DeleteButton.onClick.RemoveAllListeners();
                        if (capturedIsSubItem)
                        {
                            slot.DeleteButton.onClick.AddListener(() => OnSubItemDelete(capturedParent, capturedKey, capturedName));
                            slot.DeleteButton.gameObject.SetActive(true);
                        }
                        else
                        {
                            slot.DeleteButton.onClick.AddListener(() => OnPinDelete(capturedKey, capturedName, capturedIsGroup));
                            slot.DeleteButton.gameObject.SetActive(true);
                        }
                        slot.DeleteButton.onClick.AddListener(UIBuilder.PlayButtonSFX);
                    }

                    if (slot.PlusButton != null)
                    {
                        slot.PlusButton.onClick.RemoveAllListeners();
                        if (!capturedIsGroup)
                        {
                            if (capturedIsSubItem)
                                slot.PlusButton.onClick.AddListener(() => OnSubItemCountChange(capturedParent, capturedKey, 1));
                            else
                                slot.PlusButton.onClick.AddListener(() => OnPinCountChange(capturedKey, 1));
                        }
                        slot.PlusButton.onClick.AddListener(UIBuilder.PlayButtonSFX);
                        slot.PlusButton.gameObject.SetActive(!capturedIsGroup);
                    }

                    if (slot.MinusButton != null)
                    {
                        slot.MinusButton.onClick.RemoveAllListeners();
                        bool showMinus = !capturedIsGroup && capturedCount > 1;
                        if (showMinus)
                        {
                            if (capturedIsSubItem)
                                slot.MinusButton.onClick.AddListener(() => OnSubItemCountChange(capturedParent, capturedKey, -1));
                            else
                                slot.MinusButton.onClick.AddListener(() => OnPinCountChange(capturedKey, -1));
                        }
                        slot.MinusButton.onClick.AddListener(UIBuilder.PlayButtonSFX);
                        slot.MinusButton.gameObject.SetActive(showMinus);
                    }

                    slot.SetSelectionMode(_isSelectionMode);
                }
                else
                {
                    if (slot.gameObject.activeSelf)
                    {
                        slot.SetActive(false);
                        if (slot.NameText != null) slot.NameText.text = "";
                        if (slot.CountText != null) slot.CountText.text = "";
                        if (slot.Icon != null) slot.Icon.sprite = null;
                        slot.RecipeKey = null;
                    }
                }
            }

            if (_myPinsPanel.EmptyText != null)
            {
                _myPinsPanel.EmptyText.gameObject.SetActive(displayItems.Count == 0);
            }

            int ungroupedCount = 0;
            foreach (var item in displayItems)
            {
                if (!item.IsGroup && !item.IsSubItem) ungroupedCount++;
            }
            // Force layout recalculation after pool visibility changes.
            Canvas.ForceUpdateCanvases();
            _myPinsPanel.RefreshLayout();
            DebugLogger.Verbose($"My Pins list refreshed: {displayItems.Count} items ({ungroupedCount} individual)");
        }

        // Puts a row's material cells on the strip's first line while they fit beside each other, and
        // each further cell on the next line that has room, so a recipe with many materials does not
        // widen the row past the panel. The station badge stays at the first line's end, under the
        // row's buttons, and the cells share what is left of that line; the lines below have the whole
        // width. Widths are estimated from the texts and measured against the scroll area, minus its
        // scrollbar whether shown or not, so a row does not change when the scrollbar appears. Returns
        // how many lines the cells use.
        private int PlaceMaterialCells(MyPinItemUI slot, int matCount)
        {
            if (slot.MaterialsRoot == null) return 1;

            int lineCount = 1;
            int[] lineOf = null;
            RectTransform list = _myPinsPanel.PinListRoot as RectTransform;
            HorizontalLayoutGroup lineLayout = slot.MaterialsRoot.GetComponent<HorizontalLayoutGroup>();
            StationBadgeUI badge = slot.Badge;

            if (slot.MaterialsLine2 != null && list != null && lineLayout != null && matCount > 0)
            {
                float width = list.rect.width;
                RectTransform scrollArea = (list.parent != null) ? list.parent.parent as RectTransform : null;
                ScrollbarViewportFitter fitter = (scrollArea != null) ? scrollArea.GetComponent<ScrollbarViewportFitter>() : null;
                if (fitter != null)
                    width = scrollArea.rect.width - fitter.ScrollbarWidth;

                float room = width - lineLayout.padding.horizontal;
                if (slot.RowLayout != null)
                    room -= slot.RowLayout.padding.horizontal;

                float firstRoom = room;
                if (badge != null && badge.gameObject.activeSelf)
                {
                    float levelWidth = (badge.LevelText != null && badge.LevelText.gameObject.activeSelf)
                        ? badge.LevelText.preferredWidth : 0f;
                    firstRoom -= lineLayout.spacing + badge.IconSize + 2f + levelWidth;
                }

                // Not laid out yet: one line, as before the strip had more than one.
                if (firstRoom > 0f)
                {
                    float iconSize = (RecipePinnerPlugin.MaterialIconSize == null) ? 18f : RecipePinnerPlugin.MaterialIconSize.Value;
                    float used = 0f;
                    float lineRoom = firstRoom;
                    lineOf = new int[matCount];

                    for (int m = 0; m < matCount; m++)
                    {
                        MyPinMaterialUI cell = slot.MaterialCells[m];
                        float textWidth = (cell != null && cell.AmountText != null) ? cell.AmountText.preferredWidth : 0f;
                        float add = iconSize + 2f + textWidth;

                        // A cell alone on a line stays there, even if it is wider than the line.
                        if (used > 0f && used + lineLayout.spacing + add > lineRoom)
                        {
                            lineCount++;
                            used = 0f;
                            lineRoom = room;
                        }

                        used += (used > 0f ? lineLayout.spacing : 0f) + add;
                        lineOf[m] = lineCount - 1;
                    }
                }
            }

            while (slot.ExtraLines.Count < lineCount - 2)
            {
                LayoutElement extraLayout;
                Transform extraLine = UIBuilder.CreateMyPinMaterialLine(slot.transform, lineLayout.spacing, out extraLayout);
                slot.ExtraLines.Add(extraLine);
                slot.ExtraLineLayouts.Add(extraLayout);
            }

            for (int m = 0; m < slot.MaterialCells.Count; m++)
            {
                MyPinMaterialUI cell = slot.MaterialCells[m];
                if (cell == null) continue;

                int line = (lineOf != null && m < matCount) ? lineOf[m] : 0;
                Transform target = slot.MaterialsRoot;
                if (line == 1)
                    target = slot.MaterialsLine2;
                else if (line >= 2)
                    target = slot.ExtraLines[line - 2];

                if (cell.transform.parent != target)
                    cell.transform.SetParent(target, false);
                cell.transform.SetAsLastSibling();
            }

            if (badge != null)
            {
                if (badge.transform.parent != slot.MaterialsRoot)
                    badge.transform.SetParent(slot.MaterialsRoot, false);
                badge.transform.SetAsLastSibling();
            }

            return lineCount;
        }

        // A recipe crafted from any one of its requirements shows its one summary row, as on the HUD.
        private static List<PinnedResData> GetStripResources(PinnedRecipeData pin)
        {
            if (pin == null) return null;
            if (pin.AnyOneRow != null) return new List<PinnedResData> { pin.AnyOneRow };
            return pin.Resources;
        }
    }

    /// <summary>
    /// Internal display data for My Pins list items.
    /// </summary>
    internal class MyPinDisplayItem
    {
        public string Key;
        public string DisplayName;
        public Sprite Icon;
        public int Count;
        public bool IsGroup;
        public bool IsSubItem;
        public string ParentGroupName;
        public PinGroupData GroupData;

        // The row's own materials. Null for a group row, which deliberately shows none: a group's
        // merged list is what hid "which member could I craft right now" in the first place.
        public List<PinnedResData> Resources;

        // The pin whose station badge this row shows. Null for a group row, which has none.
        public PinnedRecipeData BadgePin;
    }
}
