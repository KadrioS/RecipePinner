using System.Text.RegularExpressions;

namespace ValheimRecipePinner
{
    // Builds and takes apart the pin key string. It touches no Unity type, so the unit-test
    // project compiles it as well as the mod.
    public static class PinKey
    {
        private static readonly Regex UpgradeStarRegex = new Regex(@"\s*★(\d+)(F)?$", RegexOptions.Compiled);

        public static string BuildOrdinalKey(string recipeName, int ordinal)
        {
            return $"{recipeName}#{ordinal}";
        }

        // A "#N" suffix is only ever produced by BuildOrdinalKey, and only for a name several
        // recipes share.
        public static bool TrySplitOrdinal(string key, out string baseName, out int ordinal)
        {
            baseName = null;
            ordinal = 0;

            int hashIndex = key.LastIndexOf('#');
            if (hashIndex > 0 && int.TryParse(key.Substring(hashIndex + 1), out ordinal))
            {
                baseName = key.Substring(0, hashIndex);
                return true;
            }

            return false;
        }

        public static string BuildUpgradeKey(string prefabName, int level, bool forgeRoute)
        {
            return forgeRoute
                ? $"{prefabName} ★{level}F"
                : $"{prefabName} ★{level}";
        }

        // levelText is returned unparsed: the caller decides what an unreadable level means.
        public static bool TrySplitUpgrade(string key, out string baseName, out string levelText)
        {
            baseName = null;
            levelText = null;

            Match starMatch = UpgradeStarRegex.Match(key);
            if (!starMatch.Success) return false;

            baseName = key.Substring(0, starMatch.Index).Trim();
            levelText = starMatch.Groups[1].Value;
            return true;
        }

        // Which cost an upgrade pin shows is part of its key, not of where the player is standing:
        // an "F" after the level means the Forge of Potential, which charges a single upgrader
        // resource instead of the ordinary materials. Reading it from the key is what keeps a
        // pinned row from changing every time the player walks up to that station and back.
        public static bool IsForgeUpgradeKey(string recipeKey)
        {
            if (string.IsNullOrEmpty(recipeKey)) return false;

            Match routeMatch = UpgradeStarRegex.Match(recipeKey);
            return routeMatch.Success && routeMatch.Groups[2].Success;
        }

        // Every surface that draws a pin name derives the level here. The HUD and My Pins used to
        // build their names independently, which is how My Pins ended up showing no level at all
        // and drawing two upgrades of one item as identical rows.
        public static string BuildUpgradeLevelSuffix(string recipeKey)
        {
            if (string.IsNullOrEmpty(recipeKey)) return string.Empty;

            Match levelMatch = UpgradeStarRegex.Match(recipeKey);
            if (!levelMatch.Success) return string.Empty;

            return " ★" + levelMatch.Groups[1].Value;
        }
    }
}
