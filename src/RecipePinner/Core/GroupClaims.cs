using System.Collections.Generic;

namespace ValheimRecipePinner
{
    // Claim arithmetic over the pin collections, passed in rather than owned, so the unit-test
    // project can run it without the game. RecipeManager's methods of the same purpose call these.
    public static class GroupClaims
    {
        /// <summary>
        /// Returns how many total claims all groups make on this recipe.
        /// Uses MemberCounts (variable per-group claims) instead of flat 1-per-group.
        /// </summary>
        public static int ClaimCount<TGroup>(Dictionary<string, TGroup> groups, string recipeKey)
            where TGroup : GroupClaimData
        {
            int count = 0;
            foreach (var grp in groups.Values)
            {
                if (grp.MemberCounts.TryGetValue(recipeKey, out int mc))
                    count += mc;
                else if (grp.MemberRecipeKeys.Contains(recipeKey))
                    count += 1; // Fallback for legacy data without MemberCounts
            }
            return count;
        }

        /// <summary>
        /// The effective pin count DisbandGroup would leave behind: the group's row goes, and each
        /// member becomes a row unless other groups still claim every copy of it.
        /// </summary>
        public static int EffectivePinCountAfterDisband<TGroup>(
            Dictionary<string, int> pinned,
            Dictionary<string, TGroup> groups,
            string groupName)
            where TGroup : GroupClaimData
        {
            if (!groups.TryGetValue(groupName, out TGroup group))
                return EffectivePinCount(pinned, groups);

            int count = groups.Count - 1;
            foreach (var kvp in pinned)
            {
                int claimCount = ClaimCount(groups, kvp.Key);
                if (group.MemberRecipeKeys.Contains(kvp.Key))
                    claimCount -= group.MemberCounts.TryGetValue(kvp.Key, out int memberClaim) ? memberClaim : 1;
                if (kvp.Value > claimCount)
                    count++;
            }
            return count;
        }

        /// <summary>
        /// Returns the effective (visual) pin count:
        /// each group = 1 pin, each recipe with excess beyond group claims = 1 pin.
        /// Used for limit checks instead of raw PinnedRecipes.Count.
        /// </summary>
        public static int EffectivePinCount<TGroup>(Dictionary<string, int> pinned, Dictionary<string, TGroup> groups)
            where TGroup : GroupClaimData
        {
            int count = groups.Count;
            foreach (var kvp in pinned)
            {
                int claimCount = ClaimCount(groups, kvp.Key);
                if (kvp.Value > claimCount)
                    count++;
            }
            return count;
        }

        public static List<string> DisplayPinOrder<TGroup>(
            Dictionary<string, int> pinned,
            List<string> order,
            Dictionary<string, TGroup> groups)
            where TGroup : GroupClaimData
        {
            List<string> displayOrder = new List<string>();
            List<string> deferredExcess = new List<string>();
            HashSet<string> deferredSet = new HashSet<string>();
            Dictionary<string, string> lastClaimingGroup = new Dictionary<string, string>();

            foreach (string entry in order)
            {
                if (!entry.StartsWith("GROUP:")) continue;

                string groupName = entry.Substring(6);
                if (!groups.TryGetValue(groupName, out TGroup group)) continue;

                foreach (string memberKey in group.MemberRecipeKeys)
                    lastClaimingGroup[memberKey] = groupName;
            }

            foreach (string entry in order)
            {
                if (entry.StartsWith("GROUP:"))
                {
                    string groupName = entry.Substring(6);
                    if (groups.ContainsKey(groupName))
                    {
                        displayOrder.Add(entry);
                        AppendDeferredExcessForGroup(displayOrder, deferredExcess, deferredSet, lastClaimingGroup, groupName);
                    }
                    continue;
                }

                if (!pinned.TryGetValue(entry, out int count)) continue;

                int claims = ClaimCount(groups, entry);
                if (claims <= 0)
                {
                    displayOrder.Add(entry);
                    continue;
                }

                if (count <= claims)
                    continue;

                if (lastClaimingGroup.ContainsKey(entry))
                {
                    if (deferredSet.Add(entry))
                        deferredExcess.Add(entry);
                }
                else
                {
                    displayOrder.Add(entry);
                }
            }

            foreach (string entry in deferredExcess)
                displayOrder.Add(entry);

            return displayOrder;
        }

        private static void AppendDeferredExcessForGroup(
            List<string> displayOrder,
            List<string> deferredExcess,
            HashSet<string> deferredSet,
            Dictionary<string, string> lastClaimingGroup,
            string groupName)
        {
            for (int i = 0; i < deferredExcess.Count;)
            {
                string recipeKey = deferredExcess[i];
                if (lastClaimingGroup.TryGetValue(recipeKey, out string lastGroup) && lastGroup == groupName)
                {
                    displayOrder.Add(recipeKey);
                    deferredSet.Remove(recipeKey);
                    deferredExcess.RemoveAt(i);
                    continue;
                }

                i++;
            }
        }
    }
}
