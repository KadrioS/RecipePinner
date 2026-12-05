using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ValheimRecipePinner
{
    public static class ReflectionHelper
    {
        private static Func<float> _getGuiScale;
        private static Func<InventoryGui, Transform> _getRecipeListRoot;
        private static Func<InventoryGui, object> _getAvailableRecipes;
        private static Func<InventoryGui, Container> _getCurrentContainer;
        private static Func<InventoryGui, Animator> _getInventoryAnimator;
        private static Func<InventoryGui, Recipe> _getCraftRecipe;
        private static Func<InventoryGui, ItemDrop.ItemData> _getCraftUpgradeItem;
        private static Func<Hud, Piece> _getHoveredPiece;
        private static FieldInfo[] _blockingInventoryPanelFields;
        public static Func<Container, long, bool> CheckContainerAccess;


        public static float currentGuiScaleValue = 1.0f;

        static ReflectionHelper()
        {
            InitializeReflection();
        }

        public static void InitializeReflection()
        {
            DebugLogger.Log("Reflection init");
            int successCount = 0;
            int failCount = 0;

            try
            {
                // GuiScaler
                FieldInfo f_scale = AccessTools.Field(typeof(GuiScaler), "m_largeGuiScale");
                if (f_scale != null && f_scale.IsStatic)
                {
                    _getGuiScale = System.Linq.Expressions.Expression.Lambda<Func<float>>(
                        System.Linq.Expressions.Expression.Field(null, f_scale)
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ GuiScaler.m_largeGuiScale");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ GuiScaler.m_largeGuiScale not found");
                }

                // InventoryGui - Recipe List Root
                FieldInfo f_root = AccessTools.Field(typeof(InventoryGui), "m_recipeListRoot");
                if (f_root != null)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(InventoryGui), "arg");
                    _getRecipeListRoot = System.Linq.Expressions.Expression.Lambda<Func<InventoryGui, Transform>>(
                        System.Linq.Expressions.Expression.Field(param, f_root), param
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ InventoryGui.m_recipeListRoot");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ InventoryGui.m_recipeListRoot not found");
                }

                // InventoryGui - Available Recipes
                FieldInfo f_recipes = AccessTools.Field(typeof(InventoryGui), "m_availableRecipes");
                if (f_recipes != null)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(InventoryGui), "arg");
                    _getAvailableRecipes = System.Linq.Expressions.Expression.Lambda<Func<InventoryGui, object>>(
                        System.Linq.Expressions.Expression.Field(param, f_recipes), param
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ InventoryGui.m_availableRecipes");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ InventoryGui.m_availableRecipes not found");
                }

                // InventoryGui - Current Container
                FieldInfo f_currCont = AccessTools.Field(typeof(InventoryGui), "m_currentContainer");
                if (f_currCont != null)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(InventoryGui), "arg");
                    _getCurrentContainer = System.Linq.Expressions.Expression.Lambda<Func<InventoryGui, Container>>(
                        System.Linq.Expressions.Expression.Field(param, f_currCont), param
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ InventoryGui.m_currentContainer");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ InventoryGui.m_currentContainer not found");
                }

                // InventoryGui - Animator, whose "visible" flag is the window's own state
                FieldInfo f_animator = AccessTools.Field(typeof(InventoryGui), "m_animator");
                if (f_animator != null)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(InventoryGui), "arg");
                    _getInventoryAnimator = System.Linq.Expressions.Expression.Lambda<Func<InventoryGui, Animator>>(
                        System.Linq.Expressions.Expression.Field(param, f_animator), param
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ InventoryGui.m_animator");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ InventoryGui.m_animator not found");
                }

                // InventoryGui - Craft Recipe
                FieldInfo f_craftRecipe = AccessTools.Field(typeof(InventoryGui), "m_craftRecipe");
                if (f_craftRecipe != null)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(InventoryGui), "arg");
                    _getCraftRecipe = System.Linq.Expressions.Expression.Lambda<Func<InventoryGui, Recipe>>(
                        System.Linq.Expressions.Expression.Field(param, f_craftRecipe), param
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ InventoryGui.m_craftRecipe");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ InventoryGui.m_craftRecipe not found");
                }

                FieldInfo f_upgradeItem = AccessTools.Field(typeof(InventoryGui), "m_craftUpgradeItem");
                if (f_upgradeItem != null)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(InventoryGui), "arg");
                    _getCraftUpgradeItem = System.Linq.Expressions.Expression.Lambda<Func<InventoryGui, ItemDrop.ItemData>>(
                        System.Linq.Expressions.Expression.Field(param, f_upgradeItem), param
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ InventoryGui.m_craftUpgradeItem");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ InventoryGui.m_craftUpgradeItem not found");
                }

                // Hud - Hovered Piece
                FieldInfo f_hovered = AccessTools.Field(typeof(Hud), "m_hoveredPiece");
                if (f_hovered != null)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(Hud), "arg");
                    _getHoveredPiece = System.Linq.Expressions.Expression.Lambda<Func<Hud, Piece>>(
                        System.Linq.Expressions.Expression.Field(param, f_hovered), param
                    ).Compile();
                    successCount++;
                    DebugLogger.Verbose("✓ Hud.m_hoveredPiece");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ Hud.m_hoveredPiece not found");
                }

                // Container - Check Access
                MethodInfo m_check = AccessTools.Method(typeof(Container), "CheckAccess", new Type[] { typeof(long) });
                if (m_check != null)
                {
                    CheckContainerAccess = AccessTools.MethodDelegate<Func<Container, long, bool>>(m_check);
                    successCount++;
                    DebugLogger.Verbose("✓ Container.CheckAccess");
                }
                else
                {
                    failCount++;
                    DebugLogger.Warning("✗ Container.CheckAccess not found");
                }

                DebugLogger.Log($"Reflection done: {successCount} ok, {failCount} failed");

                if (failCount > 0)
                {
                    DebugLogger.Warning("Some reflection targets failed");
                }
            }
            catch (Exception ex)
            {
                DebugLogger.Error("Reflection init failed", ex);
            }
        }

        public static void UpdateGuiScale()
        {
            if (_getGuiScale != null)
                currentGuiScaleValue = _getGuiScale();
            else
                currentGuiScaleValue = 1.0f;
        }

        public static Transform GetRecipeListRoot(InventoryGui gui)
        {
            if (_getRecipeListRoot == null)
            {
                DebugLogger.Warning("GetRecipeListRoot delegate is null");
                return null;
            }
            return _getRecipeListRoot(gui);
        }

        public static object GetAvailableRecipes(InventoryGui gui)
        {
            if (_getAvailableRecipes == null)
            {
                DebugLogger.Warning("GetAvailableRecipes delegate is null");
                return null;
            }
            return _getAvailableRecipes(gui);
        }

        public static Container GetCurrentContainer(InventoryGui gui)
        {
            if (_getCurrentContainer == null)
            {
                DebugLogger.Verbose("GetCurrentContainer delegate is null");
                return null;
            }
            return _getCurrentContainer(gui);
        }

        public static Recipe GetCraftRecipe(InventoryGui gui)
        {
            if (_getCraftRecipe == null)
            {
                DebugLogger.Warning("GetCraftRecipe delegate is null");
                return null;
            }
            return _getCraftRecipe(gui);
        }

        public static ItemDrop.ItemData GetCraftUpgradeItem(InventoryGui gui)
        {
            return _getCraftUpgradeItem?.Invoke(gui);
        }

        public static Piece GetHoveredPiece(Hud hud)
        {
            if (_getHoveredPiece == null)
            {
                DebugLogger.Verbose("GetHoveredPiece delegate is null");
                return null;
            }
            return _getHoveredPiece(hud);
        }

        // The inventory window's own "visible" flag, set the moment the game opens or closes it.
        // InventoryGui.IsVisible() stays true for up to two frames after a close, so a layout that
        // follows it lags the window.
        public static bool IsInventoryShown()
        {
            InventoryGui gui = InventoryGui.instance;
            if (gui == null) return false;
            Animator animator = _getInventoryAnimator != null ? _getInventoryAnimator(gui) : null;
            if (animator == null) return InventoryGui.IsVisible();
            return animator.GetBool("visible");
        }

        public static bool IsBlockingInventoryPanelOpen(InventoryGui gui)
        {
            if (gui == null) return false;

            foreach (FieldInfo field in GetBlockingInventoryPanelFields())
            {
                object value = field.GetValue(gui);
                if (IsActiveUnityObject(value))
                    return true;
            }

            return false;
        }

        private static FieldInfo[] GetBlockingInventoryPanelFields()
        {
            if (_blockingInventoryPanelFields != null)
                return _blockingInventoryPanelFields;

            var fields = new System.Collections.Generic.List<FieldInfo>();
            foreach (FieldInfo field in typeof(InventoryGui).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                string name = field.Name.ToLowerInvariant();
                if (!name.Contains("troph") &&
                    !name.Contains("skill") &&
                    !name.Contains("compendium") &&
                    !name.Contains("texts"))
                {
                    continue;
                }

                if (typeof(GameObject).IsAssignableFrom(field.FieldType) || typeof(Component).IsAssignableFrom(field.FieldType))
                    fields.Add(field);
            }

            _blockingInventoryPanelFields = fields.ToArray();
            return _blockingInventoryPanelFields;
        }

        private static bool IsActiveUnityObject(object value)
        {
            if (value is GameObject go)
                return go.activeInHierarchy;

            if (value is Component component)
                return component.gameObject != null && component.gameObject.activeInHierarchy;

            return false;
        }


        /// <summary>
        /// Returns the build-menu piece currently under the mouse pointer, or null.
        ///
        /// Valheim 1.0 feeds its hovered-piece state only from BuildUiPieceButton's
        /// OnPointerEnter / OnPointerExit events, so a button that appears under a cursor
        /// that has not moved never registers - when the build menu opens over the pointer,
        /// or after toggling a favourite rebuilds the button list from its pool. Asking the
        /// EventSystem what is under the pointer right now is correct whatever that cached
        /// state happens to hold, and it respects scroll masks and draw order.
        /// </summary>
        public static Piece GetBuildMenuPieceUnderPointer()
        {
            try
            {
                EventSystem eventSystem = EventSystem.current;
                if (eventSystem == null) return null;

                _pointerRaycastData = _pointerRaycastData ?? new PointerEventData(eventSystem);
                _pointerRaycastData.position = Input.mousePosition;

                _pointerRaycastResults.Clear();
                eventSystem.RaycastAll(_pointerRaycastData, _pointerRaycastResults);

                foreach (RaycastResult hit in _pointerRaycastResults)
                {
                    if (hit.gameObject == null) continue;

                    BuildUiPieceButton button = hit.gameObject.GetComponentInParent<BuildUiPieceButton>();
                    if (button != null && button.Piece != null) return button.Piece;
                }

                return null;
            }
            catch (Exception ex)
            {
                DebugLogger.Warning($"GetBuildMenuPieceUnderPointer failed: {ex.Message}");
                return null;
            }
        }

        private static PointerEventData _pointerRaycastData;
        private static readonly System.Collections.Generic.List<RaycastResult> _pointerRaycastResults =
            new System.Collections.Generic.List<RaycastResult>();
    }

    public static class InputHelper
    {
        public static bool IsInputBlocked()
        {
            if (GroupNameDialog.IsDialogOpen)
                return true;

            if (ConfirmDialog.IsDialogOpen)
                return true;

            if (PinCountPanel.IsOpen)
                return true;

            if (Console.IsVisible())
            {
                return true;
            }

            if (Menu.IsVisible())
                return true;

            if (Chat.instance != null && Chat.instance.HasFocus())
            {
                return true;
            }

            if (TextInput.IsVisible())
                return true;

            // The map's pin-name field and the build menu's search box are not TextInput, so the
            // check above misses them; vanilla's own PlayerController.TakeInput lists them separately.
            if (Minimap.InTextInput())
                return true;

            Hud hud = Hud.instance;
            if (hud != null && hud.m_buildUi != null && hud.m_buildUi.SearchFieldFocused)
                return true;

            return false;
        }

        public static bool IsMouseOverRect(RectTransform rect, bool logHit = true)
        {
            if (rect == null)
            {
                DebugLogger.Verbose("IsMouseOverRect: rect is null");
                return false;
            }

            bool result = RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition);

            if (result && logHit)
                DebugLogger.Verbose($"Mouse over rect: {rect.gameObject.name}");

            return result;
        }
    }
}
