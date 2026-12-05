using UnityEngine;
using UnityEngine.UI;

namespace ValheimRecipePinner
{
    /// <summary>
    /// The pin count panel: a slider and a number field that choose how many copies of one recipe to
    /// pin, with Confirm and Cancel. Built by UIBuilder.CreatePinCountPanel.
    /// </summary>
    public class PinCountPanel : MonoBehaviour
    {
        public const int SliderMax = 20;
        public const int TypedMax = 99;

        public RectTransform PanelRect;
        public Button BackdropButton;
        public Text TitleText;
        public Slider CountSlider;
        public InputField CountInput;
        public Button ConfirmButton;
        public Button CancelButton;
        public Button RemoveButton;

        public static PinCountPanel Instance { get; private set; }

        /// <summary>
        /// True while the panel is shown; the input gates in RecipePinner.cs read it.
        /// </summary>
        public static bool IsOpen { get; private set; }

        /// <summary>
        /// True while the number field has keyboard focus.
        /// </summary>
        public static bool FieldFocused
        {
            get { return IsOpen && Instance != null && Instance.CountInput != null && Instance.CountInput.isFocused; }
        }

        private System.Action<string, int> _onConfirm;
        private System.Action<string> _onRemove;
        private string _key;
        private int _value;
        private bool _fromInventory;
        private bool _syncing;
        private bool _wired;
        private bool _closeOnEnable;
        private int _enterFrame = -1;

        private void Awake()
        {
            Instance = this;
        }

        private void OnEnable()
        {
            // The parent was switched off while the panel was open: OnDisable cleared IsOpen, so
            // do not let the panel come back visible with no state behind it.
            if (_closeOnEnable)
            {
                _closeOnEnable = false;
                gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            if (IsOpen)
            {
                IsOpen = false;
                _onConfirm = null;
                _onRemove = null;
                _closeOnEnable = true;
                DebugLogger.Warning("PinCountPanel: disabled while open, input released");
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
                IsOpen = false;
            }
        }

        public static void CloseIfOpen()
        {
            if (IsOpen && Instance != null)
                Instance.Close();
        }

        public void Show(string key, string title, int startValue, Vector2 screenPos, bool fromInventory, System.Action<string, int> onConfirm, bool canRemove, System.Action<string> onRemove)
        {
            WireListeners();

            _key = key;
            _onConfirm = onConfirm;
            _onRemove = onRemove;
            _fromInventory = fromInventory;

            if (TitleText != null)
                TitleText.text = title;
            SetValue(Mathf.Clamp(startValue, 1, TypedMax));
            if (RemoveButton != null)
                RemoveButton.gameObject.SetActive(canRemove);

            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            IsOpen = true;

            LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRect);
            PlaceBelow(screenPos);

            DebugLogger.Log($"PinCountPanel: opened for {key} (start {_value}, fromInventory={fromInventory})");
        }

        // The panel's top edge sits just below the pointer; with no room below it opens above, and it
        // is kept inside the screen either way.
        private void PlaceBelow(Vector2 screenPos)
        {
            RectTransform root = (RectTransform)transform;
            Canvas canvas = root.GetComponentInParent<Canvas>();
            Camera cam = null;
            if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                cam = canvas.worldCamera;

            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screenPos, cam, out local))
                local = root.rect.center;

            Rect area = root.rect;
            Vector2 size = PanelRect.rect.size;
            const float gap = 14f;

            Vector2 p = local - area.center;
            float top = p.y - gap;
            if (top - size.y < -area.height * 0.5f)
                top = p.y + gap + size.y;

            float halfW = Mathf.Max(0f, area.width * 0.5f - size.x * 0.5f);
            float x = Mathf.Clamp(p.x, -halfW, halfW);
            float minTop = -area.height * 0.5f + size.y;
            float maxTop = area.height * 0.5f;
            top = Mathf.Clamp(top, Mathf.Min(minTop, maxTop), maxTop);

            PanelRect.anchoredPosition = new Vector2(x, top);

            DebugLogger.Log($"PinCountPanel: placed at ({x:0}, {top:0}); root {area.width:0}x{area.height:0}, canvas '{(canvas != null ? canvas.name : "none")}' {(canvas != null ? canvas.renderMode.ToString() : "")}");
        }

        private void SetValue(int value)
        {
            _value = value;
            _syncing = true;
            if (CountSlider != null)
                CountSlider.value = Mathf.Clamp(value, 1, SliderMax);
            if (CountInput != null)
                CountInput.text = value.ToString();
            _syncing = false;
        }

        private void WireListeners()
        {
            if (_wired) return;
            _wired = true;

            if (CountSlider != null)
                CountSlider.onValueChanged.AddListener(OnSliderChanged);
            if (CountInput != null)
                CountInput.onEndEdit.AddListener(OnFieldEndEdit);
            if (ConfirmButton != null)
                ConfirmButton.onClick.AddListener(Confirm);
            if (CancelButton != null)
                CancelButton.onClick.AddListener(Cancel);
            if (RemoveButton != null)
                RemoveButton.onClick.AddListener(Remove);
            if (BackdropButton != null)
                BackdropButton.onClick.AddListener(Cancel);
        }

        private void OnSliderChanged(float v)
        {
            if (_syncing) return;

            _value = Mathf.RoundToInt(v);
            _syncing = true;
            if (CountInput != null)
                CountInput.text = _value.ToString();
            _syncing = false;
        }

        // Runs on Enter and on losing focus. An empty or out-of-range entry is corrected and said so,
        // never silently ignored.
        private void OnFieldEndEdit(string text)
        {
            if (!IsOpen) return;

            int parsed;
            bool ok = int.TryParse(text, out parsed);
            int clamped = Mathf.Clamp(ok ? parsed : _value, 1, TypedMax);
            if (!ok || clamped != parsed)
            {
                string msg = RecipePinnerPlugin.Instance?.LocalizationMgr?.GetText("pin_count_adjusted")
                             ?? "Count must be between 1 and 99";
                if (Player.m_localPlayer != null)
                    Player.m_localPlayer.Message(MessageHud.MessageType.Center, msg);
            }
            SetValue(clamped);

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                _enterFrame = Time.frameCount;
        }

        private void Update()
        {
            if (!IsOpen) return;

            Player player = Player.m_localPlayer;
            bool gone = player == null || player.IsDead() || player.InCutscene() || player.IsTeleporting();
            bool context = _fromInventory
                ? (InventoryGui.instance != null && InventoryGui.IsVisible())
                : (player != null && player.InPlaceMode() && Hud.InBuildUi());
            if (gone || !context)
            {
                Close();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cancel();
            }
            else if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                     && !FieldFocused && _enterFrame != Time.frameCount)
            {
                Confirm();
            }
        }

        private void Confirm()
        {
            if (!IsOpen) return;

            string key = _key;
            int value = _value;
            System.Action<string, int> callback = _onConfirm;

            DebugLogger.Log($"PinCountPanel: Confirm {key} x{value}");
            Close();
            if (callback != null)
                callback(key, value);
        }

        private void Cancel()
        {
            if (!IsOpen) return;

            DebugLogger.Log("PinCountPanel: Cancel");
            Close();
        }

        private void Remove()
        {
            if (!IsOpen) return;

            string key = _key;
            System.Action<string> callback = _onRemove;

            DebugLogger.Log($"PinCountPanel: Remove {key}");
            Close();
            if (callback != null)
                callback(key);
        }

        public void Close()
        {
            if (!IsOpen) return;

            IsOpen = false;
            _onConfirm = null;
            _onRemove = null;
            gameObject.SetActive(false);
        }
    }
}
