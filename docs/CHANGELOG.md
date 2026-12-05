# Changelog

### 1.7.0

#### Added

* Each pin now shows which crafting station it needs: the station's icon and its minimum level, at the right of the pin's name and in My Pins. Inside that station's area the level turns green when the station is good enough and red when it is not. Build pieces and Forge of Potential upgrades show the station without a level. You can turn it off with Show Station Requirement.
* A pin count panel: hold the pin key (Mouse2 by default) over a recipe or a build piece, in the inventory or in build mode, and a small panel opens below the pointer. Drag the slider (1-20) or click the number and type up to 99, then Confirm to pin that many copies, or Unpin to remove the recipe's own copies (a group keeps its share). A quick tap still pins one copy, on release. Esc, Cancel, a click outside, or pressing the key again closes the panel without changing anything. A new setting, `HotkeyPinCount` (off by default), opens the panel with its own key; the pin key then pins on press. The Controls window lists it too.

* In My Pins, an expanded group is now drawn inside a thin frame, and its members start at the same left edge as the pins outside it, so a group is easier to tell apart from the pins around it.

#### Fixed

* With a group and three or more single pins, your pins at the bottom right no longer disappear when you open the inventory; the group's card gets shorter to fit under the crafting window instead.
* In My Pins, a pin with many materials (such as the Fishing Hat) now puts the materials that do not fit on further lines, instead of growing wider than the window and pushing its buttons out.
* Your pins no longer flash in the wrong place or size for a moment when you open or close the inventory.

---

### 1.6.3

#### Fixed

* In the vertical layout, a long Gathering List now stops above the bottom of the screen, or above Valheim's key hints when those are turned on in the game's settings, and counts the materials that do not fit in a "+N" cell, instead of running off the screen.
* With the inventory open, your pins at the bottom right now hide before they touch the crafting window's bottom edge, instead of a little after.
* In the vertical layout, a narrow Gathering List (List Width below 266) now shows fewer columns instead of letting the last one spill outside its box.

---

### 1.6.2

#### Changed

* When you enter the game or switch characters, the Gathering List opens by itself if you have enough pins for its Auto Open setting, unless you closed it with its key. A list you closed with the key stays closed, also after a restart.

#### Fixed

* With Auto Open Gathering List At set to 0 or 1, crafting, building or deleting a pin in My Pins no longer closes the Gathering List when one pin is left. The list now closes by itself only below the number you set.
* Removing your last pin now closes the Gathering List, so it no longer opens by itself the next time you pin a single recipe.
* Switching characters no longer opens or closes the Gathering List by itself.
* With Chest Scanning on, My Pins now updates its material counts when a chest scan finishes, as your pins on screen do, instead of waiting until you reopen it.

---

### 1.6.1

#### Fixed

* Pressing the Clear All key twice on the death screen no longer deletes all your pins. None of Recipe Pinner's keys do anything while you are dead.
* If saving your pins fails, for example because antivirus or cloud sync has the file locked, the backup copy of your pins is no longer deleted along the way.
* The message for a pin that cannot be removed because it is in a group no longer ends in a stray backslash (`"Starter Kit\`) in English and 28 other languages.
* With the Pin key set to None, the Pin and Unpin hints no longer show empty key boxes. They are hidden instead.

---

### 1.6.0

#### Added

* While your inventory is open, your pins and the Gathering List sit on the inventory window's own wooden background, so they look like part of the game's windows. You can turn this off with the new Inventory Background setting.
* With a single pin and the Gathering List closed, opening a chest moves that pin beside the chest, where the Gathering List would go. You can turn this off with the new Single Pin Beside Chest setting.
* New setting, Show Pins Only With Inventory (off by default): show your pins and the Gathering List only while your inventory is open (any crafting station, cauldron or chest counts) or while you hold a building tool.

#### Changed

* The Gathering List's Auto Open setting is now a number: the Gathering List opens by itself once that many recipes are pinned, and closes again below it. The default is 2, as before; 0 never opens it by itself. If you had Auto Open turned off, it becomes 0.
* In the bottom-right layout, which is also where your pins go while the inventory is open, the pins now line up with the crafting window above them. If you never changed that position, it moves for you.
* With your inventory open and no chest, the Gathering List no longer hides behind the crafting window: it goes under your inventory, where a chest window would open, and moves down with extra inventory rows. A single pin goes there too while the Gathering List is closed.
* While your inventory is open, a large group shows only as many material rows as fit under the crafting window; the rest are counted in its "+N" cell.
* Beside an open chest, the Gathering List now lines up with the top of the chest window. If you never changed its position, it moves for you.
* The Gathering List remembers whether it was open: the game starts with it the way you left it, and it no longer opens by itself at every launch just because you have enough pins.

#### Fixed

* Opening the Gathering List with its key while your inventory is open no longer flashes it for a moment in the wrong place.
* A Gathering List you closed with its key no longer reopens by itself when you open or close your inventory, change the layout, or respawn. It stays closed until your pin count drops below the Auto Open number and comes back up.
* The Gathering List no longer stays invisible when it opens by itself with your inventory closed, for example when you pin a second build piece with the hammer.
* Walking away from an open chest with your inventory still open no longer makes the Gathering List disappear; it moves under your inventory.
* With the pins hidden (F7) and only the Gathering List showing, more than 4 columns no longer spill out of its background.
* Clear in My Pins now also closes the Gathering List, as the Clear All key does, so it no longer reopens with your next pin.
* The Gathering List now shows a material that is enough only together with your chests in the same colour as your pins do (yellow by default), instead of the "enough" colour.
* Recipes that need only one of their ingredients, such as Raw fish, now count as one entry in groups and in the Gathering List too, as they already did on their own pin, instead of listing every fish as required.
* Closing your inventory or a chest with the Gathering List open no longer makes the pins jump sideways for a moment.
* At a large GUI scale, the pins no longer hide behind the crafting window while your inventory is open; when they do not fit under it they step aside until you close the inventory, and the Gathering List under your inventory still shows every material.

---

### 1.5.6

#### Fixed

* The Pin and Unpin hints in the game's button-hint bar now follow a language change, and disappear while the mod is turned off.
* With the Unpin key set to None, the Unpin hint no longer shows an empty key box.
* Changing a setting while the mod is turned off no longer brings back frozen pins on the HUD - after switching characters, even another character's pins.
* With the build menu open, the button-hint bar no longer runs off the right edge of the screen or squeezes its labels. When the Pin and Unpin hints do not fit, the bar now shrinks just enough to fit. You can turn this off with the new Fit Key Hint Bar setting under Controls.
* The Pin and Unpin hints now name keys the way the game does ("Mouse-3" instead of "Middle Button"), and the Unpin hint in the build bar has its "+" between the two keys again.
* My Pins: a group's members now show their materials even when two recipes share a name (for example Jewelcrafting's gem recipes).
* My Pins: a build piece pinned twice no longer shows its count twice ("2x Wood wall" next to "x2").
* A large group's "+N" cell on the HUD is no longer misdrawn when the Gathering List material font size is 22.
* My Pins: material counts now update while the panel is open, for example when you pick up wood with it open.
* The "Cannot remove: in group" message is now translated.
* Recipes that need only one of their ingredients, such as Raw fish, now show one row, "Any one of 12", instead of listing every fish as required, and their pin turns ready as soon as you have one. Groups and the Gathering List still list every option for now.
* Material amounts no longer disappear from the Gathering List and from large groups when the Gathering List material font size is above 15. The cells now grow with the font.

---

### 1.5.5

#### Fixed

* Dragging the Maximum Pins slider in Configuration Manager no longer deletes pins on the way. The new limit is applied once you let go and close the settings window; until then, the pins over the limit wait on a second page.
* Clear All's key no longer works while the pause menu is open.
* The backup of your pin list (the `.bak` file next to it) now keeps your last different list. Before, every autosave overwrote it, so after clearing your pins the backup was cleared too at the next save.
* Dying, going through a portal or entering a cutscene with a Recipe Pinner window open now closes it together with your inventory. Before, the window, My Pins and the inventory stayed on screen - after a portal, until you closed them yourself.
* Pressing Enter on a group name that already exists now says the name is taken, instead of saying it cannot be empty.
* Crafting five at once with Left Shift now removes five pinned copies, not one.
* The Chest Scanner no longer counts chests inside someone else's ward that you cannot open. This covers Valheim's own ward; wards from WardIsLove are not covered yet.

---

### 1.5.4

#### Fixed

* With Quick Stack Store installed, the Gathering List beside an open chest no longer hides behind its buttons. The list now moves past them on its own, and stays where it was when they are hidden or not installed.
* Fixed three ways your pins could be lost or overwritten: pressing Clear All's key twice at the main menu and then entering the same character again, a save file that could not be read for a moment (it was then saved empty), and changing Maximum Pins while the mod was turned off, which could write one character's pins into another character's save. Recipe Pinner now only saves pins it has actually read for the character you are playing.
* Maximum Pins now holds when you add another copy of a recipe that is in a group, or disband a group. If the result would not fit, you get "List Full!" and nothing changes - the disband confirmation does not even open. Before, the extra pins went through and the next start removed your newest ones.
* Lowering Maximum Pins now removes the pins at the end of the list as you see it. A recipe's extra copy shown after its group could be kept while the group itself was removed.
* A pin is no longer removed when the craft does not happen - for example when a material leaves your inventory while the craft bar is filling.

---

### 1.5.3

#### Fixed

* Typing a map pin name or a build menu search no longer triggers Recipe Pinner's hotkeys. A name with two P's in it - "copper", say - could clear every pin you had.
* Fixed Recipe Pinner stopping until a restart - no hotkeys, no Gathering List updates - after you returned to the main menu and entered a world again with more pins than fit on one page. No pins were lost.
* The pins now stay behind the map when you open it, like the rest of the HUD, instead of covering it.
* Typing a group name no longer triggers other mods' hotkeys - Quick Stack Store's restock on L, for example. Mods that respect Valheim's own text boxes now see the group name field as one.
* With My Little UI installed, changing its status effect list setting now moves the pins straight away, instead of after a restart. On a server that syncs that setting, the pins now follow the server's value too.

---

### 1.5.1

#### Fixed

* The Unpin hint no longer appears when there is nothing to unpin. It shows once you have a pin the shortcut can remove, and stays hidden while every pin you have is inside a group - a group member can only be taken out from the My Pins panel.
* Fixed the Gathering List's Open/Close line being blank after you return to the main menu and enter a world again. It used to come back only when you opened your inventory.

---

### 1.5.0

#### Added

* Upgrades can now be pinned for the Forge of Potential. Pin an upgrade while standing at that station and the pin asks for the single Idol it charges, instead of the ordinary materials it does not use. Pin the same upgrade anywhere else and you get the ordinary materials, as before. You can keep both pins at once, and crafting the upgrade clears both.
* Upgrade levels past an item's usual quality cap can be pinned. Only the Forge of Potential can reach them, and pins used to refuse those levels outright.
* Every row in My Pins shows its own materials, with the same have/required numbers and colours the HUD uses. A group's own row shows none - open it, and each member shows its own, so you can tell which one you are able to craft right now.
* The Pin and Unpin keys now appear in Valheim's button-hint bar, next to the game's own, while the inventory, a container or the build menu is open. Rebind a key and the hint follows it.
* New settings for the materials row - icon size, text size and height - and for how far the pins move out of the button-hint bar's way.

#### Fixed

* A pinned upgrade no longer disappears when an attempt at the Forge of Potential goes wrong. That station can fail and drop the item a level, or destroy it, and the pin was being removed as though the upgrade had worked. It now clears only when the item really did reach the level you pinned.
* Pins are no longer hidden behind Valheim's button-hint bar. That bar is on by default and sits exactly where the pin list does while your inventory is open or you are sailing; the list now moves out of its way and settles back when the bar is gone. Turn off `AvoidKeyHintBar` if you would rather it did not, or change `KeyHintBarOffset` for a different gap.
* My Pins now shows which upgrade level a pin is for. A ★2 and a ★3 pin of the same item used to draw as two identical rows.

---

### 1.4.1

#### Fixed

* Fixed pressing Caps Lock while typing a group name starting your character auto-running. Typing in the mod's name box now stops the character, the same way typing in chat or the console does — and Caps Lock still types capitals.
* Fixed not being able to walk while a confirmation dialog was open. Delete, disband and clear now leave you free to move, like Valheim's own Compendium and Skills panels. Only the group-name box stops the character.

---

### 1.4.0 — Valheim 1.0.7 compatibility

**This version requires Valheim 1.0 or newer.** It cannot run on older game versions — if you are still on 0.221.x, stay on 1.3.2. It also needs BepInEx pack 5.4.2350 or newer.

Valheim 1.0 changed enough that the mod stopped working entirely, and testing the rebuild turned up three more things the update had broken. All four are fixed below.

#### Fixed

* Fixed the mod doing nothing on Valheim 1.0. A game method the mod calls changed shape in 1.0, so the mod failed on every frame before it could draw anything — it loaded, and then nothing appeared. Rebuilt against 1.0.
* Fixed pinned upgrades asking for too little from level 4 up. Valheim 1.0 changed how upgrade costs scale and the pin was still using the old maths — a stone axe level 4 pin asked for 6 stone where the game wanted 8. Levels 2 and 3 were always right.
* Fixed the new Idols showing as a required material on every pin. They are used only at the Forge of Potential, and only as an alternative to the ordinary upgrade materials, so pins no longer list them.
* Fixed pinning a build piece not working on the first press, so you had to move off the piece and back on before it would pin. Valheim 1.0's rebuilt build menu only registers a piece as hovered when the cursor actually moves onto it, which never happened when the menu opened under your cursor or after the piece list refreshed. Pinning now works on the first press, wherever the cursor already is.

---

### 1.3.2

#### Added

* Pin a recipe more than once and each material row now also shows what a single one costs, in brackets. Ten stone axes need fifty wood, so the row reads `8/50(5)` — the total stays red while `(5)` turns green as soon as you can afford one axe. Turn it off with `ShowSingleUnitRequirement`.
* Hovering the My Pins button now shows its name above it, the way Valheim's own Compendium, Skills and Trophies buttons do.

#### Changed

* The My Pins button has moved. It used to sit in the crafting panel's header, on top of the crafting station's own picture; it now sits to the left of the tab row, and its default size is 30 rather than 40.

  * Note: if you never changed `MyPinsButtonPosition` or `MyPinsButtonSize`, the new placement is applied for you once, on your first launch after updating. If you had set either one yourself, nothing moves. Either setting puts the button wherever you want it, including back where it was.

#### Fixed

* Fixed the delete button on a pinned recipe removing a group instead, when a group had been given exactly the same name as that recipe. Both buttons now always act on the row they belong to, and group names stay unrestricted.
* Fixed a language file the mod cannot read failing silently. When fewer than half the expected lines are read, it now warns with the file name and the count, so a broken translation no longer looks exactly like a working one.
* Fixed every launch reloading the translations, the recipe cache and the UI once at the main menu, because startup registered a language change that had not happened.

---

### 1.3.1

#### Added

* Added a `group_name_empty` localization key for the empty-group-name message, translated in all 36 shipped language files.

#### Changed

* `ContainerGatheringListPosition` now sets the gap between the chest window's top-right corner and the Gathering List's top-left corner, instead of an offset from the screen centre. The default is `(90, 2)`.

  * Note: Values saved under the old meaning have a negative X. Those are recognised and replaced by the new default, so the panel does not move for anyone updating. Set a positive X to choose your own spacing.

* Reduced the work done every frame while the Gathering List is open. The material list, its colours and text, its layout rebuilds, its placement setup and the inventory tally behind every pin's material counts are now recalculated only when something actually changes.

#### Fixed

* Fixed recipes that share an internal name pinning as a single entry whose counter simply climbed instead of pinning separately. Jewelcrafting gems are the clearest case: a gem's separate recipes now pin as separate entries, each with its own materials and its own auto-unpin.

  * Note: gem pins saved before this update need to be unpinned and pinned again once to separate them. Every other pin is unaffected and loads unchanged.

* Fixed the Gathering List sitting in the wrong place beside an open chest at any game UI scale other than 80 — drifting away from the chest window at smaller scales, and ending up behind the inventory panel at larger ones. It is now placed from the chest window itself and follows it at every scale and resolution.
* Fixed opening or closing the inventory sending the pinned-recipe HUD back to page 1. The same cause was also tearing the HUD down twice every time it was rebuilt.
* Fixed the Confirm button doing nothing at all when the group name field was left empty. It now says the name cannot be empty and keeps the dialog open with what you typed.
* Fixed an upgrade recipe with no item data throwing an error out of the crafting hook. Such a recipe is now refused, both when pinning and when auto-unpinning, instead of producing a pin with an empty name.
* Fixed the layout width and spacing settings accepting zero or negative values, which left the HUD unusable with no explanation. Widths now accept 50-1000 and spacings 0-200.
* Fixed the Controls ("i") button playing its click sound twice.
* Fixed a "Cannot create canvas" warning that could repeat every frame while the game HUD was unavailable.

---

### 1.3.0

#### Added

* Added **Pin Groups**: select multiple pins and combine them into a named group with a merged resource list and a stacked-cards group icon.
* Added a new **My Pins** management panel, accessible from the inventory screen, for viewing, selecting, grouping, disbanding, and removing pins.
* Added expandable sub-item views in the My Pins panel for managing individual group members.
* Added per-group member claim counts, allowing recipes to belong to multiple groups or remain partially available as individual pins.
* Added persistent group/order support: Pin Groups, group member counts, and pin/group ordering are now saved and loaded alongside existing pinned recipe data.
* Added Compact Group Layout (`GroupCompactThreshold`): groups with many unique materials automatically switch to a compact grid layout to save HUD space. The threshold applies immediately without restarting, and the grid's column count is derived from your configured pin width.
* Added `GroupCompactMaxRows`: controls how many grid rows a compact group pin shows before the remaining materials collapse into a `+N` cell. Changes apply immediately without restarting.
* Added a full-list mode for lone groups: a group pinned on its own drops the `+N` cell and shows every material, turning it into a permanent gathering list.
* Added confirmation and group-naming dialogs with input locking so game controls do not interfere while typing.
* Added a Controls Info panel, accessible via the info button in the My Pins panel, showing keybindings and usage instructions.
* Added configurable Unpin modifier (`HotkeyUnpin`): hold it while pressing the Pin hotkey over a recipe or build piece to decrease/remove that pin.
* Added a dedicated building auto-unpin setting (`AutoUnpinAfterBuilding`), separate from crafting auto-unpin behavior.
* Added configurable column count for the Gathering List grid, with automatic panel resizing in horizontal layouts.
* Added new HUD icon size settings for recipe, material, and group icons.
* Added new My Pins panel/button configuration options.
* Added missing language files to the `RecipePinner_languages` folder so every Valheim-supported language now has a translation file.

  * Note: Some translations may be imperfect because they were AI-assisted. Please report any incorrect translations.

#### Changed

* Building-piece auto-unpin is now controlled by its own `AutoUnpinAfterBuilding` setting instead of sharing the crafting auto-unpin setting.
* Improved building auto-unpin handling for placed building pieces.
* Improved recipe/build hotkey handling so invalid contexts no longer trigger unintended pin/unpin behavior.
* Improved save/load reliability for pinned recipes and pin order.
* The clear-all hotkey now asks for confirmation instead of wiping every pin on a single press: press it once to arm, then again within two seconds.
* Improved Gathering List positioning and layout behavior in horizontal HUD layouts.
* Improved HUD/Gathering List behavior when pins are hidden or when the Gathering List is shown by itself.
* Improved MyLittleUI AutoDetect compatibility, including better vertical placement when MyLittleUI status lists are disabled.
* Improved MyLittleUI config parsing so only exact `Enable = true/false` values in the relevant sections are read.
* Improved localization parsing, including support for common escaped characters and different line endings.
* Reorganized config categories for clearer ordering and grouping.

  * Note: Because config category names changed, some users may need to review or reapply existing config values.

#### Fixed

* Fixed recipes with multiple output variants (for example Bronze 1x and Bronze 5x) always pinning the first variant. The hovered row is now matched exactly instead of by display name, so the 5x recipe pins its own 5x material cost. This also affects mods that add 1x/5x crafting options.
* Fixed the mod overwriting your pin save file with empty data while it was disabled. With `EnableMod = false`, two consecutive saves could permanently erase every pinned recipe.
* Fixed cleared pins not being saved immediately after using the clear-all hotkey.
* Fixed auto-unpin results being lost when the game closed without a clean exit.
* Fixed pins loading without validation after switching characters within the same session.
* Fixed pin saves to use an atomic temp-file replace with a `.bak` backup instead of writing directly to the final save file.
* Fixed duplicate save entries producing duplicate pin order and UI entries.
* Fixed impossible edited-save upgrade pins such as `★999` being accepted.
* Fixed `MaximumPins` reductions not trimming, rebuilding, and paginating pins consistently.
* Fixed pagination/page-size behavior when `MaximumPins < PinsPerPage`.
* Fixed Recipe Pinner hotkeys firing behind non-crafting inventory panels such as Skills, Trophies, and Compendium.
* Fixed the unpin combination acting or logging outside valid recipe and build contexts.
* Fixed possible crashes, null-reference edge cases, or missing display data when recipes, build pieces, modded resources, Gathering List slots, pin slots, or resource slot UI components contain incomplete data.
* Fixed `RefreshRecipeCache` forcing the HUD visible for a frame even when the overlay was hidden.
* Fixed HUD visibility becoming inconsistent after clearing all pins while the overlay was hidden.
* Fixed player death/null-player UI handling so pinned HUD overlays hide together with the rest of the game HUD.
* Fixed shutdown save-path warnings when the mod is destroyed after the player name has already been cleared.
* Fixed Gathering List positioning when HUD pins are hidden: pagination spacing no longer leaves an empty offset, so the Gathering List can move into the first pin position correctly.
* Fixed an issue in horizontal layout mode where the Gathering List retained an incorrect offset and gap because anchors were not reset correctly in gathering-list-only mode.
* Fixed Gathering List placement in MyLittleUI vertical AutoDetect mode when its status lists are disabled.
* Fixed Chest Scan runtime toggling so enabling or disabling it through a mod manager takes effect without restarting the game.
* Fixed stale container references not being cleared when Chest Scan is disabled.
* Fixed container cleanup so destroyed containers are removed from tracking more reliably.
* Fixed Chest Scan re-enable behavior so active containers are scanned again after toggling the feature back on.
* Fixed inventory item count recalculation occurring every frame during Chest Scan; it is now only evaluated when a container scan trigger condition is met.
* Fixed the `LanguageOverride` config value flowing into a file path without sanitizing.

---

### 1.2.5

* Updated the changelog structure for Hexium's version history.
* Updated the internal plugin version to 1.2.5.
* No gameplay, feature, or functional changes were made compared to version 1.2.4.

---

### 1.2.4
- Fixed Gathering List positioning issues across all layout modes when pins are hidden via toggle (F7).
- Fixed Gathering List not repositioning to chest location when pins are hidden and a chest is opened.
- Fixed Gathering List visibility being reset when changing config settings while only the Gathering List is visible.
- Fixed an issue where the Gathering List wouldn't update inventory amounts while pins were hidden (F7 mode).
- Fixed a potential bug where clearing all pins while a chest is open could cause the Gathering List panel to remain orphaned on the screen.
- Fixed reflection initialization log reporting inaccurate success/fail counts.
- Fixed inconsistent logging in MyLittleUI config reader.
- Added value range (8-40) to font size config entries to prevent invalid values.
- Removed dead code and cleaned up leftover code artifacts.
- Refactored UIManager into partial classes for better code organization.

---

### 1.2.3
⚠️ **IMPORTANT NOTE FOR EXISTING USERS:** Due to layout improvements, the default position for the Gathering List while a chest is open has changed. Please delete your old .cfg file or manually update the InventoryGatheringListPosition setting to x: -400, y: 320 in the config file properly align it.

**Developer Note:** When I released version 1.2.0, I didn’t have the chance to thoroughly test the mod, and while trying to fix some issues, I ended up breaking other things. If you encounter any bugs, please don’t hesitate to report them via Discord (kadrio) or GitHub. Thank you for your patience!
- Fixed Gathering List incorrectly multiplying material amounts when the same recipe was pinned multiple times.
- Fixed Gathering List opening empty on the first pin instead of waiting for 2+ pins.
- Fixed Gathering List not clearing its data when all pins were removed.
- Fixed an issue where the Gathering List's position while a chest is open.
- Please report bugs.

---

### 1.2.2
- Optimized memory usage and eliminated unnecessary log outputs by ensuring the game's containers are no longer tracked in the background when the Chest Scanner feature is disabled.
- A new “Work in Progress” section and new features for “Future Plans” have been added to the README file.
- No need to delete config file.

---

### 1.2.1
- README file fixed only. No need to delete config file.

---

### 1.2.0
- ⚠️ IMPORTANT: The configuration structure has been heavily overhauled. Please delete your old com.Kadrio.RecipePinner.cfg file before launching the game!
- 🌍 LOCALIZATION UPDATE: Added new translation keys for the Gathering List (`gathering_title`, `gathering_opened`, `gathering_closed`, `gathering_empty`, `gathering_hint`). The 13 default languages are already updated, but if you use a custom language file, please update it!
- Added a new 'Gathering List' panel (Toggle: F8) that aggregates total required materials across all pinned recipes.
- Added automatic visibility logic for the Gathering List (auto-opens when 2+ recipes are pinned, auto-closes when below 2).
- Added a 'Craft Readiness Indicator' to pins, displaying a colored accent bar (green = ready to craft, red = missing materials).
- Added Auto-Unpin functionality that automatically removes recipes from the screen after crafting or building them.
- Inventory/Chest Awareness: When opening your inventory or a chest, the pins will now automatically temporarily switch to the existing 'Bottom Right Horizontal' layout so they don't block the screen.
- The Gathering List will also reposition itself next to the chest panel for easy comparison.
- Implemented real-time live-updating for the Gathering List while interacting with chest contents.
- Improved UI aesthetics by dynamically aligning all pin heights on each page to match the longest panel, preventing jagged layouts and ensuring a clean, uniform look.
- Optimized overall performance by significantly reducing unnecessary UI rebuilds and per-frame calls.
- Improved general codebase stability through extensive cleanup.

---

### 1.1.4
- In the 1.1.3 update, I put in an old DLL lol (sorry).

---

### 1.1.3
- Fixed upgrade recipes (★3, ★4) showing incorrect material amounts — now correctly calculates costs based on upgrade level.
- Optimized container scanning with a movement cooldown to prevent excessive scans.
- Reduced memory allocations by reusing container snapshot buffers instead of creating new lists each scan.
- Improved dictionary access efficiency across TogglePin, AutoUnpinHook, and AutoUnpinBuildHook using TryGetValue pattern.
- Removed unused legacy PinnedRecipe.cs file.

---

### 1.1.2
- Added full support for tracking Item Upgrades (pinning directly from the Upgrade tab).
- Added smart auto-unpin logic to correctly distinguish between crafting new items and upgrading existing ones.
- Added new localization keys (max_level, no_upgrade_cost) for upgrade notifications.
- Optimized internal logic with reflection caching to improve performance and reduce overhead.
- Note: Users with custom language files must update them to include new keys to avoid missing text.

---

### 1.1.1
- Updated installation instructions in README. No code changes.

---

### 1.1.0
- Added pagination system to handle large numbers of pins (configurable 'PinsPerPage').
- Added visual pagination indicators (diamond dots) with configurable size, spacing, and opacity.
- Added 'Cycle Page' hotkey (Default: LeftAlt) to switch between pages.
- Fixed critical issue where auto-unpinning did not work for construction/hammer placement (added Player.PlacePiece hook).
- Fixed 'Save path invalid' and 'ObjectDB null' warnings in logs during startup/shutdown.
- Optimized UI rendering with dirty-check mechanism to improve performance.
- Updated configuration handling.

---

### 1.0.2
- Fixed an issue where using the Middle Mouse Button to remove/deconstruct build pieces would accidentally pin the recipe. Pinning is now restricted to hovering over HUD icons only.

---

### 1.0.1
- Fixed README images

---

### 1.0.0
- Initial Release