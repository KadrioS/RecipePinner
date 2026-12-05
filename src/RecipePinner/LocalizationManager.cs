using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace ValheimRecipePinner
{
    public class LocalizationManager
    {
        private readonly RecipePinnerPlugin _plugin;
        private readonly Dictionary<string, string> _localizedText = new Dictionary<string, string>();

        private static readonly Dictionary<string, string> _defaultEnglish = new Dictionary<string, string>
        {
            { "pinned", "Recipe Pinned!" },
            { "unpinned", "Pin Removed" },
            { "list_full", "List Full!" },
            { "added_more", "Added More: {0}x" },
            { "decreased", "Decreased: {0}x" },
            { "cleared", "Pinned Recipes Cleared" },
            { "clear_confirm_hotkey", "Press again to clear all pins" },
            { "max_level", "Max Level Reached" },
            { "no_upgrade_cost", "No upgrade cost found" },
            { "forge_route", "Idol" },
            { "hint_pin", "Pin" },
            { "hint_unpin", "Unpin" },
            { "gathering_title", "GATHERING LIST" },
            { "gathering_opened", "Gathering List Opened" },
            { "gathering_closed", "Gathering List Closed" },
            { "gathering_empty", "No Recipes Pinned" },
            { "gathering_hint", "Open/Close: {0}" },
            { "mypins_title", "MY PINS" },
            { "mypins_button", "Pins" },
            { "mypins_empty", "No Recipes Pinned" },
            { "group_button", "Group" },
            { "group_confirm", "Confirm" },
            { "group_cancel", "Cancel" },
            { "group_name_prompt", "Enter group name:" },
            { "group_name_empty", "Group name cannot be empty" },
            { "group_created", "Group Created: {0}" },
            { "group_disbanded", "Group Disbanded: {0}" },
            { "group_select_hint", "Select pins to group" },
            { "group_min_select", "Select at least 2 pins" },
            { "group_need_more", "At least 2 pins needed to create a group" },
            { "group_create_failed", "Group could not be created" },
            { "group_name_exists", "Group '{0}' already exists" },
            { "confirm_delete_group", "Delete group \"{0}\" and all member pins?" },
            { "confirm_delete_pin", "Delete \"{0}\"?" },
            { "confirm_remove_member", "Remove \"{0}\" from group \"{1}\"?" },
            { "confirm_button", "Confirm" },
            { "cancel_button", "Cancel" },
            { "confirm_disband_group", "Disband group \"{0}\"? Members will become individual pins." },
            { "clear_button", "Clear" },
            { "clear_confirm_msg", "Remove all pins?" },
            { "close_button", "Close" },
            { "controls_title", "CONTROLS" },
            { "controls_config_note_single", "Controls can be changed in the config file." },
            { "howto_header", "HOW TO USE" },
            { "howto_pin", "Hover over a recipe in the crafting menu and press [{0}] to pin it." },
            { "howto_unpin", "Hold [{0}] and press [{1}] to unpin a recipe." },
            { "howto_toggle_hud", "Press [{0}] to show or hide the pinned recipe overlay." },
            { "howto_gathering", "Press [{0}] to open or close the gathering list." },
            { "howto_next_page", "Press [{0}] to cycle through HUD pages." },
            { "howto_clear_all", "Press [{0}] to remove all pinned recipes." },
            { "keybindings_header", "KEY BINDINGS" },
            { "ctrl_pin", "Pin Recipe" },
            { "ctrl_unpin", "Unpin  (hold + Pin Recipe key)" },
            { "ctrl_toggle_hud", "Toggle HUD Visibility" },
            { "ctrl_gathering", "Toggle Gathering List" },
            { "ctrl_next_page", "Next HUD Page" },
            { "ctrl_clear_all", "Clear All Pins" },
            { "remove_in_group", "Cannot remove: in group \"{0}\"" },
            { "any_one_of", "Any one of {0}" },
            { "pin_count_adjusted", "Count must be between 1 and 99" },
            { "pin_count_remove", "Unpin" },
            { "ctrl_pin_count", "Pin Count Panel" }
        };

        public LocalizationManager(RecipePinnerPlugin plugin)
        {
            _plugin = plugin;
            DebugLogger.Log("LocalizationManager init");
        }

        public void LoadTranslations()
        {
            _localizedText.Clear();

            string targetLang = RecipePinnerPlugin.LanguageOverride?.Value?.Trim();

            if (string.IsNullOrEmpty(targetLang) || targetLang.ToLower() == "auto")
            {
                if (Localization.instance != null)
                    targetLang = Localization.instance.GetSelectedLanguage();
                else
                    targetLang = "English";

                DebugLogger.Log($"Auto-detected language: {targetLang}");
            }
            else
            {
                DebugLogger.Log($"Using forced language: {targetLang}");
            }

            string safeLang = targetLang;
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                safeLang = safeLang.Replace(c, '_');
            }

            string pluginPath = Path.GetDirectoryName(_plugin.Info.Location);
            string langPath = Path.Combine(pluginPath, "RecipePinner_languages", $"{safeLang}.json");

            if (!File.Exists(langPath))
            {
                DebugLogger.Log($"Language file not found: {langPath} - Using default English");
                return;
            }

            try
            {
                string jsonContent = File.ReadAllText(langPath);
                int loadedCount = 0;

                // Split on all common line endings (Windows \r\n, Unix \n, old Mac \r)
                foreach (string line in jsonContent.Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    string trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed == "{" || trimmed == "}" || !trimmed.Contains(":"))
                        continue;

                    string[] parts = trimmed.Split(new[] { ':' }, 2);
                    if (parts.Length == 2)
                    {
                        string key = parts[0].Trim(',', '"', ' ', '\t', '\r');
                        // One quote per end: a greedy Trim('"') also eats an escaped quote that ends the value.
                        string val = parts[1].Trim(',', ' ', '\t', '\r');
                        if (val.StartsWith("\"")) val = val.Substring(1);
                        if (val.EndsWith("\"")) val = val.Substring(0, val.Length - 1);

                        val = UnescapeValue(val);

                        if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(val))
                        {
                            _localizedText[key] = val;
                            loadedCount++;
                        }
                    }
                }

                // A file the parser cannot read still falls back to English, silently. Warn when the
                // result is far below the expected key count - that is what a format it does not
                // understand looks like. Warning is not gated by EnableDebugLogging.
                if (loadedCount < _defaultEnglish.Count / 2)
                {
                    DebugLogger.Warning($"Only {loadedCount} of {_defaultEnglish.Count} translations were read from {safeLang}.json - the file format may not be supported (one \"key\": \"value\" pair per line is expected). The missing texts fall back to English.");
                }

                DebugLogger.Log($"Loaded {loadedCount} translations from: {targetLang}.json");
            }
            catch (System.Exception ex)
            {
                DebugLogger.Error($"Failed to load language file: {langPath}", ex);
            }
        }

        /// <summary>
        /// Decodes the escape sequences a translation file may contain, in one pass.
        ///
        /// A chain of Replace calls cannot do this correctly in any order. Decoding \" then \n
        /// then \\ means a file written as \\n - an escaped backslash followed by the letter n -
        /// has its second backslash eaten by the \n step, leaving a stray backslash and a real
        /// line break. Putting \\ first only moves the damage: a genuine \n then decodes to a
        /// lone backslash before the newline step ever sees it. The problem is that each Replace
        /// rescans what the previous one produced, so the only correct approach is to walk the
        /// string once and never re-read what has already been written.
        ///
        /// Unrecognised escapes are passed through untouched, backslash and all, so a file that
        /// uses a sequence this method does not know is left readable rather than silently
        /// mangled. A trailing lone backslash is kept as-is for the same reason.
        /// </summary>
        private static string UnescapeValue(string raw)
        {
            if (string.IsNullOrEmpty(raw) || raw.IndexOf('\\') < 0)
                return raw;

            StringBuilder sb = new StringBuilder(raw.Length);

            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];

                if (c != '\\' || i + 1 >= raw.Length)
                {
                    sb.Append(c);
                    continue;
                }

                switch (raw[i + 1])
                {
                    case '"':  sb.Append('"');  i++; break;
                    case 'n':  sb.Append('\n'); i++; break;
                    case 't':  sb.Append('\t'); i++; break;
                    case '\\': sb.Append('\\'); i++; break;
                    default:   sb.Append(c);         break;
                }
            }

            return sb.ToString();
        }

        public string GetText(string key)
        {
            if (_localizedText.TryGetValue(key, out string val))
            {
                DebugLogger.Verbose($"Translation found for '{key}': {val}");
                return val;
            }

            if (_defaultEnglish.TryGetValue(key, out string defVal))
            {
                DebugLogger.Verbose($"Using default English for '{key}': {defVal}");
                return defVal;
            }

            DebugLogger.Warning($"No translation found for key: {key}");
            return key;
        }
    }
}
