using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ValheimRecipePinner
{
    // Which crafting station a pin needs, at what level, and whether the station the player stands
    // at is enough. The requirement comes from the key and the recipe only; the colour is the one
    // part read from where the player is.
    public static class StationBadge
    {
        public const int StateNeutral = 0;
        public const int StateGreen = 1;
        public const int StateRed = 2;

        // Wider than any station's build area; each station found is then held to its own area.
        private const float SearchRadius = 100f;

        private static CraftingStation _upgraderStation;
        private static readonly List<CraftingStation> _found = new List<CraftingStation>();
        private static readonly Dictionary<string, int> _levelInRange = new Dictionary<string, int>();
        private static int _levelFrame = -1;

        public static void Resolve(PinnedRecipeData data, Recipe r, string recipeKey, RecipeManager recipeMgr)
        {
            data.StationName = null;
            data.StationIcon = null;
            data.StationLevel = 0;
            data.StationState = StateNeutral;

            if (r == null || string.IsNullOrEmpty(recipeKey)) return;

            CraftingStation station = null;
            int level = 0;

            if (PinKey.TrySplitUpgrade(recipeKey, out string baseName, out string levelText))
            {
                if (!int.TryParse(levelText, out int quality)) return;

                if (PinKey.IsForgeUpgradeKey(recipeKey))
                {
                    // The game counts the upgrader station as level 1 always, so a number would say nothing.
                    station = FindUpgraderStation();
                    level = 0;
                }
                else
                {
                    // The fake upgrade recipe carries no station; the base recipe does.
                    Recipe baseRecipe = recipeMgr.GetRecipeByName(baseName);
                    if (baseRecipe == null) return;
                    station = baseRecipe.GetRequiredStation(quality);
                    level = baseRecipe.GetRequiredStationLevel(quality);
                }
            }
            else if (r.m_item == null)
            {
                // A build piece: its station is on the piece prefab, and pieces have no level.
                ZNetScene scene = ZNetScene.instance;
                GameObject prefab = (scene == null) ? null : scene.GetPrefab(r.name);
                Piece piece = (prefab == null) ? null : prefab.GetComponent<Piece>();
                if (piece != null) station = piece.m_craftingStation;
                level = 0;
            }
            else
            {
                station = r.GetRequiredStation(1);
                level = r.GetRequiredStationLevel(1);
            }

            if (station == null) return;

            data.StationName = station.m_name;
            data.StationIcon = station.m_icon;
            data.StationLevel = level;
        }

        // Recomputes the colour for where the player stands. Returns true when it changed.
        public static bool RefreshState(PinnedRecipeData data)
        {
            // Only the number is coloured, so a badge without one has no state to track.
            if (data == null || data.StationName == null || data.StationLevel <= 0) return false;

            int state = StateNeutral;
            int best = BestLevelInRange(data.StationName);
            if (best > 0)
                state = (best >= data.StationLevel) ? StateGreen : StateRed;

            if (state == data.StationState) return false;
            data.StationState = state;
            return true;
        }

        public static Color ColorFor(int state)
        {
            if (state == StateGreen) return RecipePinnerPlugin.ColorEnoughInInventory.Value;
            if (state == StateRed) return RecipePinnerPlugin.ColorMissing.Value;
            return Color.white;
        }

        // The highest level among stations of this name whose build area holds the player, or 0.
        // Measured once per frame and name, because every visible pin asks.
        private static int BestLevelInRange(string stationName)
        {
            if (_levelFrame != Time.frameCount)
            {
                _levelFrame = Time.frameCount;
                _levelInRange.Clear();
            }

            if (_levelInRange.TryGetValue(stationName, out int cached)) return cached;

            int best = 0;
            Player player = Player.m_localPlayer;
            if (player != null)
            {
                Vector3 point = player.transform.position;
                _found.Clear();
                CraftingStation.FindStationsInRange(stationName, point, SearchRadius, _found);

                foreach (CraftingStation cs in _found)
                {
                    if (cs == null) continue;

                    // Measured flat, as the game's own HaveBuildStationInRange does.
                    Vector3 stationPos = cs.transform.position;
                    Vector3 flat = point;
                    flat.y = stationPos.y;
                    if (Vector3.Distance(stationPos, flat) >= cs.GetStationBuildRange()) continue;

                    int stationLevel = cs.GetLevel();
                    if (stationLevel > best) best = stationLevel;
                }

                _found.Clear();
            }

            _levelInRange[stationName] = best;
            return best;
        }

        // The recipe does not reference this station, so it is found among the scene prefabs once.
        // A prefab is never destroyed while ZNetScene lives; the null check covers a new scene.
        private static CraftingStation FindUpgraderStation()
        {
            if (_upgraderStation != null) return _upgraderStation;

            ZNetScene scene = ZNetScene.instance;
            if (scene == null) return null;

            foreach (GameObject prefab in scene.m_prefabs)
            {
                if (prefab == null) continue;
                CraftingStation cs = prefab.GetComponent<CraftingStation>();
                if (cs != null && cs.m_upgrader)
                {
                    _upgraderStation = cs;
                    break;
                }
            }

            return _upgraderStation;
        }
    }

    public class StationBadgeUI : MonoBehaviour
    {
        public Image Icon;
        public Text LevelText;
        public float IconSize;

        // Hidden for a group, for a pin that needs no station, when the setting is off, or with no pin.
        // The number is drawn at the size of the name beside it; only the number carries the colour.
        public void Apply(PinnedRecipeData data, int fontSize)
        {
            bool show = data != null
                && !data.IsGroup
                && data.StationName != null
                && data.StationIcon != null
                && RecipePinnerPlugin.ShowStationRequirement.Value;

            if (gameObject.activeSelf != show)
                gameObject.SetActive(show);
            if (!show) return;

            if (Icon != null)
            {
                Icon.sprite = data.StationIcon;
                Icon.color = Color.white;
            }

            if (LevelText != null)
            {
                bool hasLevel = data.StationLevel > 0;
                if (LevelText.gameObject.activeSelf != hasLevel)
                    LevelText.gameObject.SetActive(hasLevel);
                LevelText.text = hasLevel ? data.StationLevel.ToString() : "";
                LevelText.fontSize = fontSize;
                LevelText.color = StationBadge.ColorFor(data.StationState);
            }
        }
    }
}
