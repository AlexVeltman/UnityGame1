using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

public class GameFlowUi2D : MonoBehaviour
{
    private Canvas canvas;
    private GameObject startPanel;
    private Text weaponLabel;
    private Text gameOverText;

    private PlayerAutoShooter2D playerShooter;
    private PlayerStats playerStats;

    private PlayerAutoShooter2D.WeaponMode selectedWeapon = PlayerAutoShooter2D.WeaponMode.Bow;
    private bool gameStarted;
    private bool gameOverShown;

    private void Start()
    {
        EnsureCanvas();
        EnsurePlayerRefs();
        BuildStartScreen();
        BuildGameOverText();

        if (RunProgress2D.AutoStartAfterPortal)
        {
            RunProgress2D.AutoStartAfterPortal = false;

            if (RunProgress2D.SavedWeaponMode >= 0)
            {
                selectedWeapon = (PlayerAutoShooter2D.WeaponMode)Mathf.Clamp(RunProgress2D.SavedWeaponMode, 0, 1);
            }

            StartGame();
        }
        else
        {
            Time.timeScale = 0f;
        }
    }

    private void Update()
    {
        EnsurePlayerRefs();

        if (!gameStarted)
        {
            HandleStartScreenKeyboardInput();
        }
    }

    private void EnsurePlayerRefs()
    {
        if (playerShooter == null)
        {
            playerShooter = FindObjectOfType<PlayerAutoShooter2D>();
        }

        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.OnDied -= HandlePlayerDied;
                playerStats.OnDied += HandlePlayerDied;
            }
        }
    }

    private void HandlePlayerDied()
    {
        if (gameOverShown) return;
        gameOverShown = true;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "GAME OVER";
        }

        Time.timeScale = 0f;
    }

    private void EnsureCanvas()
    {
        canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGo = new GameObject("GameUICanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();
        }

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
            eventSystem.AddComponent<InputSystemUIInputModule>();
#else
            eventSystem.AddComponent<StandaloneInputModule>();
#endif
        }
    }

    private void BuildStartScreen()
    {
        startPanel = CreateUiObject("StartPanel", canvas.transform);
        Image panelImage = startPanel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.82f);

        RectTransform panelRect = startPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Text title = CreateText("Title", startPanel.transform, $"My 2D Game - Level {Mathf.Max(1, RunProgress2D.CurrentLevel)}", 48, TextAnchor.UpperCenter);
        SetAnchoredRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(700f, 80f));

        weaponLabel = CreateText("WeaponLabel", startPanel.transform, "Weapon: Bow", 30, TextAnchor.MiddleCenter);
        SetAnchoredRect(weaponLabel.rectTransform, new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.6f), Vector2.zero, new Vector2(500f, 60f));

        Button bowButton = CreateButton(startPanel.transform, "Bow", new Vector2(-120f, -10f));
        bowButton.onClick.AddListener(() => SetWeapon(PlayerAutoShooter2D.WeaponMode.Bow));

        Button swordButton = CreateButton(startPanel.transform, "Sword", new Vector2(120f, -10f));
        swordButton.onClick.AddListener(() => SetWeapon(PlayerAutoShooter2D.WeaponMode.Sword));

        Button startButton = CreateButton(startPanel.transform, "Start Game", new Vector2(0f, -120f));
        startButton.onClick.AddListener(StartGame);

        Text hint = CreateText("Hint", startPanel.transform, "Keyboard: 1 = Bow, 2 = Sword, Enter = Start", 20, TextAnchor.MiddleCenter);
        SetAnchoredRect(hint.rectTransform, new Vector2(0.5f, 0.35f), new Vector2(0.5f, 0.35f), Vector2.zero, new Vector2(900f, 50f));
    }

    private void BuildGameOverText()
    {
        gameOverText = CreateText("GameOverText", canvas.transform, "", 72, TextAnchor.MiddleCenter);
        SetAnchoredRect(gameOverText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 120f));
        gameOverText.color = new Color(1f, 0.2f, 0.2f, 1f);
        gameOverText.gameObject.SetActive(false);
    }

    private void HandleStartScreenKeyboardInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) SetWeapon(PlayerAutoShooter2D.WeaponMode.Bow);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SetWeapon(PlayerAutoShooter2D.WeaponMode.Sword);
        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame) StartGame();
#endif
    }

    private void SetWeapon(PlayerAutoShooter2D.WeaponMode weapon)
    {
        selectedWeapon = weapon;
        if (weaponLabel != null)
        {
            weaponLabel.text = $"Weapon: {weapon}";
        }
    }

    private void StartGame()
    {
        if (gameStarted) return;
        gameStarted = true;

        EnsurePlayerRefs();
        if (playerShooter != null)
        {
            playerShooter.SetWeaponMode(selectedWeapon);
        }

        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private static GameObject CreateUiObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static Text CreateText(string name, Transform parent, string content, int size, TextAnchor alignment)
    {
        GameObject go = CreateUiObject(name, parent);
        Text txt = go.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.text = content;
        txt.fontSize = size;
        txt.alignment = alignment;
        txt.color = Color.white;
        return txt;
    }

    private static Button CreateButton(Transform parent, string label, Vector2 anchoredPos)
    {
        GameObject buttonGo = CreateUiObject(label.Replace(" ", "") + "Button", parent);
        Image image = buttonGo.AddComponent<Image>();
        image.color = new Color(0.2f, 0.2f, 0.2f, 0.95f);

        Button button = buttonGo.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
        colors.pressedColor = new Color(0.15f, 0.15f, 0.15f, 1f);
        button.colors = colors;

        RectTransform rect = buttonGo.GetComponent<RectTransform>();
        SetAnchoredRect(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, new Vector2(220f, 56f));

        Text text = CreateText("Label", buttonGo.transform, label, 24, TextAnchor.MiddleCenter);
        SetAnchoredRect(text.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);

        return button;
    }

    private static void SetAnchoredRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;
    }
}
