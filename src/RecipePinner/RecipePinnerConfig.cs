using BepInEx.Configuration;
using UnityEngine;

namespace ValheimRecipePinner
{
    // ================================================================
    // RecipePinnerPlugin — Config partial
    // All ConfigEntry declarations, BindConfigs(), and ConfigManagerAttributes
    // ================================================================
    public partial class RecipePinnerPlugin
    {
        // ── 01 - General ─────────────────────────────────────────
        public static ConfigEntry<bool> EnableMod;
        public static ConfigEntry<string> LanguageOverride;
        public static ConfigEntry<PinLayoutMode> LayoutModeConfig;
        public static ConfigEntry<int> MaximumPins;
        public static ConfigEntry<int> PinsPerPage;
        public static ConfigEntry<bool> AutoUnpinAfterCrafting;
        public static ConfigEntry<bool> AutoUnpinAfterBuilding;

        // ── 02 - Controls ────────────────────────────────────────
        public static ConfigEntry<KeyCode> HotkeyPin;
        public static ConfigEntry<KeyCode> HotkeyUnpin;
        public static ConfigEntry<KeyCode> HotkeyClearAll;
        public static ConfigEntry<KeyCode> HotkeyToggleVisibility;
        public static ConfigEntry<KeyCode> HotkeyPageSwitch;
        public static ConfigEntry<KeyCode> HotkeyGatheringList;
        public static ConfigEntry<KeyCode> HotkeyPinCount;
        public static ConfigEntry<bool> FitKeyHintBar;

        // ── 03 - Chest Scanner ───────────────────────────────────
        public static ConfigEntry<bool> EnableChestScanning;
        public static ConfigEntry<float> ChestScanRange;
        public static ConfigEntry<float> ChestScanInterval;

        // ── 04 - HUD Appearance ──────────────────────────────────
        public static ConfigEntry<float> UIScale;
        public static ConfigEntry<float> BackgroundOpacity;
        public static ConfigEntry<int> FontSizeRecipeName;
        public static ConfigEntry<int> FontSizeMaterials;
        public static ConfigEntry<int> HudRecipeIconSize;
        public static ConfigEntry<int> HudMaterialIconSize;
        public static ConfigEntry<int> HudGroupIconSize;
        public static ConfigEntry<bool> EnableCraftReadiness;
        public static ConfigEntry<bool> ShowSingleUnitRequirement;
        public static ConfigEntry<bool> ShowStationRequirement;
        public static ConfigEntry<bool> ShowPinsOnlyWithInventory;
        public static ConfigEntry<bool> InventoryBackground;

        // ── 05 - Colors ─────────────────────────────────────────
        public static ConfigEntry<Color> ColorHeader;
        public static ConfigEntry<Color> ColorEnoughInInventory;
        public static ConfigEntry<Color> ColorEnoughWithChests;
        public static ConfigEntry<Color> ColorMissing;
        public static ConfigEntry<Color> ColorCraftReady;
        public static ConfigEntry<Color> ColorCraftNotReady;

        // ── 06 - Pagination ──────────────────────────────────────
        public static ConfigEntry<Color> ColorPaginationActive;
        public static ConfigEntry<float> PaginationInactiveOpacity;
        public static ConfigEntry<int> PaginationDotSize;
        public static ConfigEntry<int> PaginationDotSpacing;

        // ── 07 - Gathering List ──────────────────────────────────
        public static ConfigEntry<bool> EnableGatheringList;
        public static ConfigEntry<int> AutoOpenGatheringListAt;
        public static ConfigEntry<int> GatheringListColumns;
        public static ConfigEntry<int> GatheringListFontSizeTitle;
        public static ConfigEntry<int> GatheringListFontSizeMaterials;
        public static ConfigEntry<Vector2> ContainerGatheringListPosition;
        public static ConfigEntry<bool> SinglePinBesideChest;

        // ── 08 - Groups ──────────────────────────────────────────
        public static ConfigEntry<int> GroupCompactThreshold;
        public static ConfigEntry<int> GroupCompactMaxRows;
        public static ConfigEntry<int> GroupIconFontSize;

        // ── 09 - My Pins Panel ───────────────────────────────────
        public static ConfigEntry<float> MyPinsPanelWidth;
        public static ConfigEntry<float> MyPinsPanelHeight;
        public static ConfigEntry<Vector2> MyPinsPanelPosition;
        public static ConfigEntry<Color> ButtonTextColor;
        public static ConfigEntry<Vector2> MyPinsButtonPosition;
        public static ConfigEntry<int> MyPinsButtonSize;
        public static ConfigEntry<float> MaterialIconSize;
        public static ConfigEntry<int> MaterialFontSize;
        public static ConfigEntry<float> MaterialStripHeight;
        public static ConfigEntry<int> ConfigVersion;
        public static ConfigEntry<bool> GatheringListOpen;
        public static ConfigEntry<bool> GatheringListClosedByHand;

        // ── 10 - Layout: Vertical ────────────────────────────────
        public static ConfigEntry<float> VerticalListWidth;
        public static ConfigEntry<float> VerticalPinSpacing;
        public static ConfigEntry<Vector2> VerticalPosition;

        // ── 11 - Layout: Horizontal (Map Side) ───────────────────
        public static ConfigEntry<float> HorizontalColumnWidth;
        public static ConfigEntry<float> HorizontalPinSpacing;
        public static ConfigEntry<Vector2> HorizontalPosition;

        // ── 12 - Layout: Horizontal (Bottom Right) ───────────────
        public static ConfigEntry<float> BottomRightColumnWidth;
        public static ConfigEntry<float> BottomRightPinSpacing;
        public static ConfigEntry<Vector2> BottomRightPosition;
        public static ConfigEntry<bool> AvoidKeyHintBar;
        public static ConfigEntry<float> KeyHintBarOffset;

        // ── 13 - Debug ───────────────────────────────────────────
        public static ConfigEntry<bool> EnableDebugLogging;

        private void BindConfigs()
        {
            // ── 01 - General ──────────────────────────────────────────────
            EnableMod = Config.Bind("01 - General", "EnableMod", true,
                new ConfigDescription("Enable or disable the mod completely.", null,
                new ConfigurationManagerAttributes { Order = 99 }));
            EnableMod.SettingChanged += (s, e) =>
            {
                if (!EnableMod.Value)
                {
                    UIMgr?.DestroyUI();
                    UIMgr?.DestroyMyPinsUI();
                    KeyHintInjector.HideAll();
                }
            };

            LanguageOverride = Config.Bind("01 - General", "LanguageOverride", "Auto",
                new ConfigDescription("Force a specific language (e.g., 'German', 'Turkish'). 'Auto' uses the game language.", null,
                new ConfigurationManagerAttributes { Order = 98 }));
            LanguageOverride.SettingChanged += (s, e) => { LocalizationMgr?.LoadTranslations(); KeyHintInjector.RefreshKeys(); RecipeMgr?.RefreshRecipeCache(); UIMgr?.DestroyUI(); UIMgr?.DestroyMyPinsUI(); };

            LayoutModeConfig = Config.Bind("01 - General", "LayoutMode", PinLayoutMode.AutoDetect,
                new ConfigDescription("HUD pin layout position.", null,
                new ConfigurationManagerAttributes { Order = 97 }));
            LayoutModeConfig.SettingChanged += (s, e) => { ReadMyLittleUIConfig(); UIMgr?.DestroyUI(); };

            MaximumPins = Config.Bind("01 - General", "MaximumPins", 10,
                new ConfigDescription("Maximum number of pins allowed at once.", new AcceptableValueRange<int>(1, 20),
                new ConfigurationManagerAttributes { Order = 96 }));
            // Configuration Manager's slider applies every step it passes, so trimming here would
            // delete rows the user only dragged through. ApplyPendingMaximumPinsTrim acts once it settles.
            MaximumPins.SettingChanged += (s, e) =>
            {
                _maximumPinsTrimPending = true;
                _maximumPinsChangedAt = Time.unscaledTime;
            };

            PinsPerPage = Config.Bind("01 - General", "PinsPerPage", 5,
                new ConfigDescription("How many pins to show per HUD page.", new AcceptableValueRange<int>(1, 10),
                new ConfigurationManagerAttributes { Order = 95 }));
            PinsPerPage.SettingChanged += (s, e) => { UIMgr?.ResetPage(); UIMgr?.DestroyUI(); };

            AutoUnpinAfterCrafting = Config.Bind("01 - General", "AutoUnpinAfterCrafting", true,
                new ConfigDescription("Automatically unpin a recipe after it is crafted.", null,
                new ConfigurationManagerAttributes { Order = 94 }));

            AutoUnpinAfterBuilding = Config.Bind("01 - General", "AutoUnpinAfterBuilding", true,
                new ConfigDescription("Automatically unpin a recipe after placing a building piece.", null,
                new ConfigurationManagerAttributes { Order = 93 }));

            // ── 02 - Controls ─────────────────────────────────────────────
            HotkeyPin = Config.Bind("02 - Controls", "HotkeyPin", KeyCode.Mouse2,
                new ConfigDescription("Hotkey to pin the currently viewed recipe.", null,
                new ConfigurationManagerAttributes { Order = 99 }));
            HotkeyPin.SettingChanged += (s, e) => KeyHintInjector.RefreshKeys();
            HotkeyUnpin = Config.Bind("02 - Controls", "HotkeyUnpin", KeyCode.LeftShift,
                new ConfigDescription("Hold this key + press the Pin hotkey over a recipe or build piece to decrease/remove that pin.", null,
                new ConfigurationManagerAttributes { Order = 98 }));
            HotkeyUnpin.SettingChanged += (s, e) => KeyHintInjector.RefreshKeys();
            HotkeyToggleVisibility = Config.Bind("02 - Controls", "HotkeyToggleVisibility", KeyCode.F7,
                new ConfigDescription("Hotkey to show/hide the HUD pin overlay.", null,
                new ConfigurationManagerAttributes { Order = 97 }));
            HotkeyGatheringList = Config.Bind("02 - Controls", "HotkeyGatheringList", KeyCode.F8,
                new ConfigDescription("Hotkey to toggle the Gathering List panel.", null,
                new ConfigurationManagerAttributes { Order = 96 }));
            HotkeyPageSwitch = Config.Bind("02 - Controls", "HotkeyPageSwitch", KeyCode.LeftAlt,
                new ConfigDescription("Press this key to cycle through HUD pages.", null,
                new ConfigurationManagerAttributes { Order = 95 }));
            HotkeyClearAll = Config.Bind("02 - Controls", "HotkeyClearAll", KeyCode.P,
                new ConfigDescription("Hotkey to clear all pinned recipes.", null,
                new ConfigurationManagerAttributes { Order = 94 }));
            FitKeyHintBar = Config.Bind("02 - Controls", "FitKeyHintBar", true,
                new ConfigDescription("Shrink Valheim's button-hint bar just enough to fit on screen when the Pin and Unpin hints would push it past the edge.", null,
                new ConfigurationManagerAttributes { Order = 93 }));
            HotkeyPinCount = Config.Bind("02 - Controls", "HotkeyPinCount", KeyCode.None,
                new ConfigDescription("Key that opens the pin count panel over a recipe or build piece. None: hold the Pin hotkey instead.", null,
                new ConfigurationManagerAttributes { Order = 92 }));

            // ── 03 - Chest Scanner ────────────────────────────────────────
            EnableChestScanning = Config.Bind("03 - Chest Scanner", "EnableChestScanning", false,
                new ConfigDescription("Count materials found in nearby chests towards requirements.", null,
                new ConfigurationManagerAttributes { Order = 99 }));
            EnableChestScanning.SettingChanged += (s, e) =>
            {
                if (EnableChestScanning.Value)
                {
                    // Re-enable: wipe stale/partial data, then do a fresh world scan
                    ContainerScanner.ClearAll();
                    ContainerMgr?.InitializeContainers();
                }
                else
                {
                    // Disabled: free all container references immediately
                    ContainerScanner.ClearAll();
                }
                RecipeMgr?.RefreshRecipeCache();
            };

            ChestScanRange = Config.Bind("03 - Chest Scanner", "ChestScanRange", 20f,
                new ConfigDescription("Radius (meters) in which chests are scanned.", new AcceptableValueRange<float>(5f, 100f),
                new ConfigurationManagerAttributes { Order = 98 }));

            ChestScanInterval = Config.Bind("03 - Chest Scanner", "ChestScanInterval", 3.0f,
                new ConfigDescription("How often (seconds) chests are re-scanned.", new AcceptableValueRange<float>(0.5f, 10f),
                new ConfigurationManagerAttributes { Order = 97 }));

            // ── 04 - HUD Appearance ───────────────────────────────────────
            UIScale = Config.Bind("04 - HUD Appearance", "UIScale", 0.75f,
                new ConfigDescription("Global UI scale multiplier.", new AcceptableValueRange<float>(0.3f, 3.0f),
                new ConfigurationManagerAttributes { Order = 99 }));
            UIScale.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            BackgroundOpacity = Config.Bind("04 - HUD Appearance", "BackgroundOpacity", 0.50f,
                new ConfigDescription("Background panel opacity (0 = transparent, 1 = opaque).", new AcceptableValueRange<float>(0f, 1f),
                new ConfigurationManagerAttributes { Order = 98 }));

            FontSizeRecipeName = Config.Bind("04 - HUD Appearance", "FontSizeRecipeName", 16,
                new ConfigDescription("Font size for recipe/group name in HUD pins.", new AcceptableValueRange<int>(8, 40),
                new ConfigurationManagerAttributes { Order = 97 }));
            FontSizeRecipeName.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            FontSizeMaterials = Config.Bind("04 - HUD Appearance", "FontSizeMaterials", 15,
                new ConfigDescription("Font size for material names and amounts in HUD pins.", new AcceptableValueRange<int>(8, 40),
                new ConfigurationManagerAttributes { Order = 96 }));
            FontSizeMaterials.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            HudRecipeIconSize = Config.Bind("04 - HUD Appearance", "HudRecipeIconSize", 28,
                new ConfigDescription("Size (px) of the recipe icon in the HUD pin header.", new AcceptableValueRange<int>(12, 64),
                new ConfigurationManagerAttributes { Order = 95 }));
            HudRecipeIconSize.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            HudMaterialIconSize = Config.Bind("04 - HUD Appearance", "HudMaterialIconSize", 20,
                new ConfigDescription("Size (px) of the material icons in the HUD pin resource list.", new AcceptableValueRange<int>(10, 48),
                new ConfigurationManagerAttributes { Order = 94 }));
            HudMaterialIconSize.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            HudGroupIconSize = Config.Bind("04 - HUD Appearance", "HudGroupIconSize", 28,
                new ConfigDescription("Size (px) of the group icon (stacked cards) in the HUD pin header.", new AcceptableValueRange<int>(12, 64),
                new ConfigurationManagerAttributes { Order = 93 }));
            HudGroupIconSize.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            EnableCraftReadiness = Config.Bind("04 - HUD Appearance", "EnableCraftReadiness", true,
                new ConfigDescription("Show a colored accent bar indicating whether a recipe can be crafted.", null,
                new ConfigurationManagerAttributes { Order = 92 }));
            EnableCraftReadiness.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            ShowSingleUnitRequirement = Config.Bind("04 - HUD Appearance", "ShowSingleUnitRequirement", true,
                new ConfigDescription("On a recipe pinned more than once, append what one unit costs in brackets, e.g. 8/50(5). The bracket is colored on its own, so it turns green as soon as a single unit is affordable.", null,
                new ConfigurationManagerAttributes { Order = 91 }));
            ShowSingleUnitRequirement.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            ShowPinsOnlyWithInventory = Config.Bind("04 - HUD Appearance", "ShowPinsOnlyWithInventory", false,
                new ConfigDescription("Show the pins and the Gathering List only while the inventory is open (any crafting station, cauldron or chest counts) or a build tool is equipped. The visibility and Gathering List hotkeys still work while they are shown.", null,
                new ConfigurationManagerAttributes { Order = 90 }));

            InventoryBackground = Config.Bind("04 - HUD Appearance", "InventoryBackground", true,
                new ConfigDescription("While the inventory is open, give each pin and the Gathering List the inventory window's own background instead of their dark boxes.", null,
                new ConfigurationManagerAttributes { Order = 89 }));

            ShowStationRequirement = Config.Bind("04 - HUD Appearance", "ShowStationRequirement", true,
                new ConfigDescription("Show the crafting station a pinned recipe needs, and its minimum level, at the right of the recipe's name on the HUD and in My Pins. Inside that station's build area the level turns green when the station is high enough and red when it is not.", null,
                new ConfigurationManagerAttributes { Order = 88 }));
            ShowStationRequirement.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            // ── 05 - Colors ───────────────────────────────────────────────
            ColorHeader = Config.Bind("05 - Colors", "ColorHeader", new Color(1f, 0.808f, 0f, 1f),
                new ConfigDescription("Recipe/group name text color.", null,
                new ConfigurationManagerAttributes { Order = 99 }));
            ColorHeader.SettingChanged += (s, e) => { RecipeMgr?.RefreshRecipeCache(); UIMgr?.DestroyUI(); };

            ColorEnoughInInventory = Config.Bind("05 - Colors", "ColorEnoughInInventory", new Color(0f, 1f, 0f, 1f),
                new ConfigDescription("Material amount color when you have enough in your inventory.", null,
                new ConfigurationManagerAttributes { Order = 98 }));
            ColorEnoughInInventory.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            ColorEnoughWithChests = Config.Bind("05 - Colors", "ColorEnoughWithChests", new Color(1f, 1f, 0f, 1f),
                new ConfigDescription("Material amount color when enough only if chests are counted.", null,
                new ConfigurationManagerAttributes { Order = 97 }));
            ColorEnoughWithChests.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            ColorMissing = Config.Bind("05 - Colors", "ColorMissing", new Color(1f, 0.33f, 0.33f, 1f),
                new ConfigDescription("Material amount color when materials are missing.", null,
                new ConfigurationManagerAttributes { Order = 96 }));
            ColorMissing.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            ColorCraftReady = Config.Bind("05 - Colors", "ColorCraftReady",
                new Color(0.2f, 0.9f, 0.3f, 0.85f),
                new ConfigDescription("Accent bar color when all materials are available.", null,
                new ConfigurationManagerAttributes { Order = 95 }));
            ColorCraftReady.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            ColorCraftNotReady = Config.Bind("05 - Colors", "ColorCraftNotReady",
                new Color(0.9f, 0.25f, 0.25f, 0.5f),
                new ConfigDescription("Accent bar color when materials are missing.", null,
                new ConfigurationManagerAttributes { Order = 94 }));
            ColorCraftNotReady.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            // ── 06 - Pagination ───────────────────────────────────────────
            ColorPaginationActive = Config.Bind("06 - Pagination", "ColorPaginationActive", new Color(1f, 0.717f, 0.368f, 1f),
                new ConfigDescription("Active page indicator dot color.", null,
                new ConfigurationManagerAttributes { Order = 99 }));
            ColorPaginationActive.SettingChanged += (s, e) => UIMgr?.UpdateUI(true);

            PaginationInactiveOpacity = Config.Bind("06 - Pagination", "PaginationInactiveOpacity", 0.30f,
                new ConfigDescription("Opacity of inactive page indicator dots.", new AcceptableValueRange<float>(0.1f, 1.0f),
                new ConfigurationManagerAttributes { Order = 98 }));
            PaginationInactiveOpacity.SettingChanged += (s, e) => UIMgr?.UpdateUI(true);

            PaginationDotSize = Config.Bind("06 - Pagination", "PaginationDotSize", 10,
                new ConfigDescription("Size of the pagination dot squares.", new AcceptableValueRange<int>(5, 20),
                new ConfigurationManagerAttributes { Order = 97 }));
            PaginationDotSize.SettingChanged += (s, e) => UIMgr?.UpdateUI(true);

            PaginationDotSpacing = Config.Bind("06 - Pagination", "PaginationDotSpacing", 8,
                new ConfigDescription("Space between pagination squares.", new AcceptableValueRange<int>(0, 20),
                new ConfigurationManagerAttributes { Order = 96 }));
            PaginationDotSpacing.SettingChanged += (s, e) => UIMgr?.UpdateUI(true);

            // ── 07 - Gathering List ───────────────────────────────────────
            EnableGatheringList = Config.Bind("07 - Gathering List", "EnableGatheringList", true,
                new ConfigDescription("Enable the Gathering List (aggregated material overview).", null,
                new ConfigurationManagerAttributes { Order = 99 }));
            EnableGatheringList.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            AutoOpenGatheringListAt = Config.Bind("07 - Gathering List", "AutoOpenGatheringListAt", 2,
                new ConfigDescription("Open the Gathering List by itself once this many recipes are pinned, and close it again below that. 0 = never. A list you close with the hotkey stays closed until the count drops below this number and climbs back to it.", new AcceptableValueRange<int>(0, 20),
                new ConfigurationManagerAttributes { Order = 98 }));

            GatheringListColumns = Config.Bind("07 - Gathering List", "GatheringListColumns", 4,
                new ConfigDescription("Number of columns in the Gathering List grid (horizontal modes only). Panel width adjusts proportionally.", new AcceptableValueRange<int>(1, 10),
                new ConfigurationManagerAttributes { Order = 97 }));
            GatheringListColumns.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            GatheringListFontSizeTitle = Config.Bind("07 - Gathering List", "GatheringListFontSizeTitle", 20,
                new ConfigDescription("Font size for the Gathering List title.", new AcceptableValueRange<int>(8, 40),
                new ConfigurationManagerAttributes { Order = 96 }));
            GatheringListFontSizeTitle.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            GatheringListFontSizeMaterials = Config.Bind("07 - Gathering List", "GatheringListFontSizeMaterials", 15,
                new ConfigDescription("Font size for material amounts in the Gathering List.", new AcceptableValueRange<int>(8, 40),
                new ConfigurationManagerAttributes { Order = 95 }));
            GatheringListFontSizeMaterials.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            ContainerGatheringListPosition = Config.Bind("07 - Gathering List", "ContainerGatheringListPosition", new Vector2(90f, 10f),
                new ConfigDescription("Gap between the container window's top-right corner and the Gathering List's top-left corner, when a chest is open. With no chest open the list takes the container window's own place under the inventory instead. X is to the right, Y is up. Values with a negative X are from the pre-1.3.1 screen-centre scheme and are ignored in favour of the default.", null,
                new ConfigurationManagerAttributes { Order = 94 }));

            SinglePinBesideChest = Config.Bind("07 - Gathering List", "SinglePinBesideChest", true,
                new ConfigDescription("With exactly one pin and the Gathering List closed, move that pin to where the Gathering List goes while the inventory is open: beside an open chest (using ContainerGatheringListPosition's gap), or in the container window's place under the inventory when no chest is open.", null,
                new ConfigurationManagerAttributes { Order = 93 }));

            // ── 08 - Groups ───────────────────────────────────────────────
            GroupCompactThreshold = Config.Bind("08 - Groups", "GroupCompactThreshold", 4,
                new ConfigDescription("Number of unique materials above which a group pin switches to compact (grid) layout. Default: 4 (triggers at 5+).",
                new AcceptableValueRange<int>(1, 10),
                new ConfigurationManagerAttributes { Order = 99 }));
            GroupCompactThreshold.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            GroupCompactMaxRows = Config.Bind("08 - Groups", "GroupCompactMaxRows", 3,
                new ConfigDescription("Number of grid rows a compact group pin shows before collapsing the rest into a \"+N\" cell. Default: 3.",
                new AcceptableValueRange<int>(1, 10),
                new ConfigurationManagerAttributes { Order = 97 }));
            GroupCompactMaxRows.SettingChanged += (s, e) => RecipeMgr?.RefreshRecipeCache();

            GroupIconFontSize = Config.Bind("08 - Groups", "GroupIconFontSize", 16,
                new ConfigDescription("Font size of the member count number displayed on the group icon.",
                new AcceptableValueRange<int>(8, 32),
                new ConfigurationManagerAttributes { Order = 98 }));
            GroupIconFontSize.SettingChanged += (s, e) => UIMgr?.DestroyUI();

            // ── 09 - My Pins Panel ────────────────────────────────────────
            MyPinsPanelWidth = Config.Bind("09 - My Pins Panel", "PanelWidth", 375f,
                new ConfigDescription("Width of the My Pins panel.", new AcceptableValueRange<float>(200f, 600f),
                new ConfigurationManagerAttributes { Order = 99 }));
            MyPinsPanelWidth.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            MyPinsPanelHeight = Config.Bind("09 - My Pins Panel", "PanelHeight", 480f,
                new ConfigDescription("Height of the My Pins panel.", new AcceptableValueRange<float>(200f, 800f),
                new ConfigurationManagerAttributes { Order = 98 }));
            MyPinsPanelHeight.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            MyPinsPanelPosition = Config.Bind("09 - My Pins Panel", "PanelPosition", Vector2.zero,
                new ConfigDescription("Position offset (X, Y) of the My Pins panel from the screen center. (0, 0) = perfectly centered.", null,
                new ConfigurationManagerAttributes { Order = 97 }));
            MyPinsPanelPosition.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            ButtonTextColor = Config.Bind("09 - My Pins Panel", "ButtonIconColor", new Color(1f, 0.631f, 0.239f, 1f),
                new ConfigDescription("Tint color of the pin icon on the My Pins button (default: #ffa13d).", null,
                new ConfigurationManagerAttributes { Order = 96 }));
            ButtonTextColor.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            MyPinsButtonPosition = Config.Bind("09 - My Pins Panel", "MyPinsButtonPosition", new Vector2(-520f, 507f),
                new ConfigDescription("Position offset (X, Y) of the My Pins button from the inventory.", null,
                new ConfigurationManagerAttributes { Order = 95 }));
            MyPinsButtonPosition.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            MyPinsButtonSize = Config.Bind("09 - My Pins Panel", "MyPinsButtonSize", 30,
                new ConfigDescription("Size of the My Pins icon button in pixels.",
                new AcceptableValueRange<int>(20, 200),
                new ConfigurationManagerAttributes { Order = 94 }));
            MyPinsButtonSize.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            MaterialIconSize = Config.Bind("09 - My Pins Panel", "MaterialIconSize", 18f,
                new ConfigDescription("Size of each material icon on a pin's materials strip, in pixels.",
                new AcceptableValueRange<float>(8f, 64f),
                new ConfigurationManagerAttributes { Order = 93 }));
            MaterialIconSize.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            MaterialFontSize = Config.Bind("09 - My Pins Panel", "MaterialFontSize", 12,
                new ConfigDescription("Font size of the have/required amount next to each material icon.",
                new AcceptableValueRange<int>(6, 32),
                new ConfigurationManagerAttributes { Order = 92 }));
            MaterialFontSize.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();

            MaterialStripHeight = Config.Bind("09 - My Pins Panel", "MaterialStripHeight", 24f,
                new ConfigDescription("Height the materials strip adds to each pin row. Raising it makes rows taller, so fewer of them fit in the panel at a given PanelHeight.",
                new AcceptableValueRange<float>(12f, 80f),
                new ConfigurationManagerAttributes { Order = 91 }));
            MaterialStripHeight.SettingChanged += (s, e) => UIMgr?.DestroyMyPinsUI();


            // ── 10 - Layout (Vertical Mode) ───────────────────────────────
            VerticalListWidth = Config.Bind("10 - Layout (Vertical Mode)", "ListWidth", 265f,
                new ConfigDescription("Width of the pin list panel.", new AcceptableValueRange<float>(50f, 1000f),
                new ConfigurationManagerAttributes { Order = 99 }));
            VerticalPinSpacing = Config.Bind("10 - Layout (Vertical Mode)", "PinSpacing", 10f,
                new ConfigDescription("Vertical spacing between pin cards.", new AcceptableValueRange<float>(0f, 200f),
                new ConfigurationManagerAttributes { Order = 98 }));
            VerticalPosition = Config.Bind("10 - Layout (Vertical Mode)", "Position", new Vector2(-40f, -250f),
                new ConfigDescription("Anchor position offset (X, Y).", null,
                new ConfigurationManagerAttributes { Order = 97 }));

            // ── 11 - Layout (Horizontal - Map Side) ──────────────────────
            HorizontalColumnWidth = Config.Bind("11 - Layout (Horizontal - Map Side)", "ColumnWidth", 265f,
                new ConfigDescription("Width of each pin column.", new AcceptableValueRange<float>(50f, 1000f),
                new ConfigurationManagerAttributes { Order = 99 }));
            HorizontalPinSpacing = Config.Bind("11 - Layout (Horizontal - Map Side)", "PinSpacing", 10f,
                new ConfigDescription("Spacing between pin cards in the column.", new AcceptableValueRange<float>(0f, 200f),
                new ConfigurationManagerAttributes { Order = 98 }));
            HorizontalPosition = Config.Bind("11 - Layout (Horizontal - Map Side)", "Position", new Vector2(-250f, -40f),
                new ConfigDescription("Anchor position offset (X, Y).", null,
                new ConfigurationManagerAttributes { Order = 97 }));

            // ── 12 - Layout (Horizontal - Bottom Right) ───────────────────
            BottomRightColumnWidth = Config.Bind("12 - Layout (Horizontal - Bottom Right)", "ColumnWidth", 265f,
                new ConfigDescription("Width of each pin column.", new AcceptableValueRange<float>(50f, 1000f),
                new ConfigurationManagerAttributes { Order = 99 }));
            BottomRightPinSpacing = Config.Bind("12 - Layout (Horizontal - Bottom Right)", "PinSpacing", 10f,
                new ConfigDescription("Spacing between pin cards in the column.", new AcceptableValueRange<float>(0f, 200f),
                new ConfigurationManagerAttributes { Order = 98 }));
            BottomRightPosition = Config.Bind("12 - Layout (Horizontal - Bottom Right)", "Position", new Vector2(-30f, 30f),
                new ConfigDescription("Anchor position offset (X, Y).", null,
                new ConfigurationManagerAttributes { Order = 97 }));
            AvoidKeyHintBar = Config.Bind("12 - Layout (Horizontal - Bottom Right)", "AvoidKeyHintBar", true,
                new ConfigDescription("Raise the pin list while Valheim's button-hint bar is on screen, so the hints do not cover it. That bar is on by default in the game's own settings.", null,
                new ConfigurationManagerAttributes { Order = 96 }));
            KeyHintBarOffset = Config.Bind("12 - Layout (Horizontal - Bottom Right)", "KeyHintBarOffset", 40f,
                new ConfigDescription("How far up the list moves while that bar is showing. Added to Position's Y, so the default 30 sits at 70.", new AcceptableValueRange<float>(0f, 300f),
                new ConfigurationManagerAttributes { Order = 95 }));

            // ── 13 - Debug ────────────────────────────────────────────────
            EnableDebugLogging = Config.Bind("13 - Debug", "EnableDebugLogging", false,
                new ConfigDescription("Enable verbose debug logging to the BepInEx console.", null,
                new ConfigurationManagerAttributes { Order = 99 }));

            // ── 14 - Internal ─────────────────────────────────────────────
            ConfigVersion = Config.Bind("14 - Internal", "ConfigVersion", 0,
                new ConfigDescription("Records which one-time config migrations have already run. Not meant to be edited.", null,
                new ConfigurationManagerAttributes { Browsable = false, Order = 1 }));
            GatheringListOpen = Config.Bind("14 - Internal", "GatheringListOpen", false,
                new ConfigDescription("Whether the Gathering List was open when the game last ran, so the next launch starts the same way. Not meant to be edited.", null,
                new ConfigurationManagerAttributes { Browsable = false, Order = 2 }));
            GatheringListClosedByHand = Config.Bind("14 - Internal", "GatheringListClosedByHand", false,
                new ConfigDescription("Whether the Gathering List was last closed with its hotkey. A list closed that way stays closed when a character enters; otherwise it opens if the pin count reaches AutoOpenGatheringListAt. Not meant to be edited.", null,
                new ConfigurationManagerAttributes { Browsable = false, Order = 3 }));

            // Migration 1 - the My Pins button placement. Its old default sat on top of the
            // crafting station's own picture, but BepInEx writes the config file on a player's
            // first run, so a changed default reaches nobody who has already played. Move only the
            // players still on both old defaults: someone who picked a position of their own gets
            // left alone, and someone who picked the old one deliberately keeps it, because this
            // runs once and then records that it has. Position and size travel together - the new
            // position was chosen with the smaller button.
            if (ConfigVersion.Value < 1)
            {
                if (MyPinsButtonPosition.Value == new Vector2(-500f, 570f) && MyPinsButtonSize.Value == 40)
                {
                    MyPinsButtonPosition.Value = new Vector2(-520f, 507f);
                    MyPinsButtonSize.Value = 30;
                    DebugLogger.Log("Config migration 1: moved the My Pins button off the crafting station icon (U11)");
                }

                ConfigVersion.Value = 1;
            }

            // Migration 2 - the on/off AutoOpenGatheringList became the AutoOpenGatheringListAt count.
            // The old key is bound only here, to carry an "off" over as 0, and then removed so it leaves
            // the file; binding it on every launch would write it back with its default.
            if (ConfigVersion.Value < 2)
            {
                ConfigEntry<bool> oldAutoOpen = Config.Bind("07 - Gathering List", "AutoOpenGatheringList", true,
                    new ConfigDescription("Replaced by AutoOpenGatheringListAt.", null,
                    new ConfigurationManagerAttributes { Browsable = false }));
                if (!oldAutoOpen.Value)
                {
                    AutoOpenGatheringListAt.Value = 0;
                    DebugLogger.Log("Config migration 2: AutoOpenGatheringList was off, AutoOpenGatheringListAt set to 0");
                }
                Config.Remove(oldAutoOpen.Definition);

                ConfigVersion.Value = 2;
            }

            // Migration 3 - the bottom-right position and the hint-bar offset got new defaults, chosen
            // together. As in migration 1, only players still on both old values are moved.
            if (ConfigVersion.Value < 3)
            {
                if (BottomRightPosition.Value == new Vector2(-40f, 40f) && Mathf.Approximately(KeyHintBarOffset.Value, 35f))
                {
                    BottomRightPosition.Value = new Vector2(-30f, 30f);
                    KeyHintBarOffset.Value = 40f;
                    DebugLogger.Log("Config migration 3: bottom-right position (-40, 40) -> (-30, 30), KeyHintBarOffset 35 -> 40");
                }

                ConfigVersion.Value = 3;
            }

            // Migration 4 - ContainerGatheringListPosition's Y. The gap is measured from the chest
            // window's rect, whose visible frame reaches 10 units above it, so the old 2 left the list
            // 8 units low. As in migration 1, only players still on the old default are moved.
            if (ConfigVersion.Value < 4)
            {
                if (ContainerGatheringListPosition.Value == new Vector2(90f, 2f))
                {
                    ContainerGatheringListPosition.Value = new Vector2(90f, 10f);
                    DebugLogger.Log("Config migration 4: ContainerGatheringListPosition (90, 2) -> (90, 10)");
                }

                ConfigVersion.Value = 4;
            }

            DebugLogger.Log("Config loaded");
        }

        public class ConfigurationManagerAttributes
        {
            public bool? ShowRangeAsPercent;
            public System.Action<BepInEx.Configuration.ConfigEntryBase> CustomDrawer;
            public bool? Browsable;
            public string Category;
            public object DefaultValue;
            public bool? HideDefaultButton;
            public bool? HideSettingName;
            public string Description;
            public string DispName;
            public int? Order;
            public bool? ReadOnly;
            public bool? IsAdvanced;
            public System.Func<object, string> ObjToStr;
            public System.Func<string, object> StrToObj;
        }
    }
}
