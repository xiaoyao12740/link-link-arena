using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class LinkLinkGame : MonoBehaviour
{
    private const int MaxHelpUses = 3;
    private const float CellSize = 58f;
    private const float CellSpacing = 7f;
    private const float BoardPadding = 10f;
    private const int CompetitorCount = 3;
    private const int MaxBufferedInputs = 8;
    private const int MaxHistoryLinesPerCategory = 50;
    private const float AutoSolveScoreMultiplier = 1.45f;
    private const int AutoSolveFinishBonusPerPair = 90;
    private const int AiStyleNovice = 0;
    private const int AiStyleSkilled = 1;
    private const int AiStyleSpeed = 2;
    private const int AiStyleScore = 3;
    private const int AiStyleAllRound = 4;
    private const int AiStyleAutoSolve = 5;

    private readonly Color[] tileColors =
    {
        new Color(0.95f, 0.31f, 0.31f),
        new Color(0.98f, 0.56f, 0.22f),
        new Color(0.95f, 0.78f, 0.26f),
        new Color(0.35f, 0.72f, 0.36f),
        new Color(0.16f, 0.65f, 0.78f),
        new Color(0.28f, 0.45f, 0.90f),
        new Color(0.57f, 0.38f, 0.85f),
        new Color(0.90f, 0.38f, 0.65f),
        new Color(0.55f, 0.42f, 0.30f),
        new Color(0.35f, 0.56f, 0.42f),
        new Color(0.32f, 0.34f, 0.38f),
        new Color(0.66f, 0.55f, 0.23f),
        new Color(0.32f, 0.62f, 0.55f),
        new Color(0.80f, 0.42f, 0.28f),
        new Color(0.46f, 0.47f, 0.78f),
        new Color(0.72f, 0.36f, 0.54f),
        new Color(0.42f, 0.65f, 0.24f),
        new Color(0.82f, 0.58f, 0.16f),
        new Color(0.24f, 0.62f, 0.86f),
        new Color(0.70f, 0.38f, 0.82f),
        new Color(0.58f, 0.52f, 0.46f),
        new Color(0.24f, 0.40f, 0.46f),
        new Color(0.78f, 0.28f, 0.32f),
        new Color(0.20f, 0.58f, 0.38f),
        new Color(0.38f, 0.44f, 0.68f),
        new Color(0.78f, 0.70f, 0.26f),
    };

    private int rows = 6;
    private int columns = 8;
    private int tileTypes = 12;
    private float currentCellSize = CellSize;
    private float currentCellSpacing = CellSpacing;
    private float currentBoardPadding = BoardPadding;

    private int[,] board;
    private int[,] initialBoardSnapshot;
    private TileView[,] tiles;
    private TileView selectedTile;
    private TileView predictedTile;
    private CanvasScaler canvasScaler;
    private Text titleText;
    private RectTransform titleRect;
    private RectTransform statusRect;
    private RectTransform statsRect;
    private RectTransform controlsRect;
    private RectTransform boardRect;
    private RectTransform pathLayer;
    private GridLayoutGroup boardLayout;
    private GameObject replayStageObject;
    private RectTransform replayStageRect;
    private GameObject sidePanelObject;
    private RectTransform sidePanelRect;
    private Text statusText;
    private Text movesText;
    private Text matchText;
    private Text scoreText;
    private Text helpText;
    private Text competitorText;
    private Text resultText;
    private RectTransform reviewButtonsPanel;
    private RectTransform leaderboardButtonsPanel;
    private GameObject replayInfoObject;
    private RectTransform replayInfoRect;
    private Text replayInfoText;
    private GameObject settingsPanel;
    private GameObject exitConfirmPanel;
    private GameObject historyPanel;
    private RectTransform historyPanelRect;
    private GameObject hotkeyPanel;
    private RectTransform hotkeyCustomContent;
    private Text hotkeyStatusText;
    private bool hotkeyCustomOpen;
    private Text historyTitleText;
    private RectTransform historyListContent;
    private GameObject historyDeleteConfirmPanel;
    private Text historyDeleteConfirmTitleText;
    private Text historyDeleteConfirmText;
    private readonly HashSet<int> selectedHistoryRows = new HashSet<int>();
    private bool pendingClearAllHistory;
    private bool pendingClearEveryHistory;
    private bool pendingScoreAdjustmentToggle;
    private Text settingsSummaryText;
    private Button startButton;
    private Button pauseButton;
    private Text startButtonLabel;
    private Text pauseButtonLabel;
    private Button hintButton;
    private Button shuffleButton;
    private Button replayButton;
    private Button settingsButton;
    private Button autoSolveButton;
    private Button allAiToggleButton;
    private Button frameQualityToggleButton;
    private Button soundToggleButton;
    private Button soundVolumeButton;
    private int moves;
    private int matches;
    private int score;
    private int combo;
    private float lastPlayerMatchTime;
    private float gameStartTime;
    private float pausedStartedAt;
    private float pausedTimeTotal;
    private float playerFinishTime;
    private int playerPathDistanceTotal;
    private readonly List<MoveRecord> playerMoves = new List<MoveRecord>();
    private readonly List<BoardStateRecord> playerBoardStates = new List<BoardStateRecord>();
    private readonly List<TimelineEvent> playerTimeline = new List<TimelineEvent>();
    private readonly List<AiCompetitor> competitors = new List<AiCompetitor>();
    private readonly List<string> replaySubjects = new List<string>();
    private readonly List<ReplayBoardView> replayBoardViews = new List<ReplayBoardView>();
    private int hintsLeft;
    private int shufflesLeft;
    private bool inputLocked;
    private bool pairRemovalRunning;
    private bool settingsPausedRound;
    private readonly Queue<TileView> bufferedTiles = new Queue<TileView>();
    private bool roundStarted;
    private bool roundPaused;
    private bool activeHint;
    private Vector2Int activeHintFirst;
    private Vector2Int activeHintSecond;
    private int pathVersion;
    private bool replayActive;
    private bool replayPlaying;
    private bool replaySelectorOpen;
    private bool watchActive;
    private bool watchSelectorOpen;
    private string replayTitle;
    private float replayTime;
    private float replayDuration;
    private Coroutine replayRoutine;
    private Vector2 lastMousePosition;
    private Vector2 lastTouchPosition;
    private bool noviceAiEnabled = true;
    private bool skilledAiEnabled = true;
    private bool masterAiEnabled = true;
    private bool masterSpeedMode = true;
    private bool masterScoreMode;
    private bool waitForSlowAi;
    private bool showAiPanelInGame = true;
    private int leaderboardMode;
    private bool aiFastSettlement;
    private bool assistedRun;
    private bool autoSolveRunning;
    private bool historySaved;
    private bool onlyRecordValidHistory = true;
    private bool useScoreAdjustment;
    private bool highFrameQualityMode;
    private bool soundEnabled = true;
    private int soundVolumePercent = 60;
    private AudioSource uiAudioSource;
    private AudioSource gameAudioSource;
    private AudioClip uiClickClip;
    private AudioClip tileSelectClip;
    private AudioClip hintClip;
    private AudioClip shuffleClip;
    private AudioClip victoryClip;
    private AudioClip panelOpenClip;
    private AudioClip panelCloseClip;
    private AudioClip toggleClip;
    private AudioClip confirmClip;
    private AudioClip backClip;
    private AudioClip autoSolveClip;
    private AudioClip[] matchSuccessClips;
    private AudioClip[] matchErrorClips;
    private readonly bool[] hotkeysEnabled = { true, true, true, true, true, true, true, true, true, true, true, true, true };
    private int middleMouseHotkeyAction = 2;
    private string currentDifficulty = "简单";
    private string currentHistoryKey = "llk_history_solo_easy";
    private bool resultsShown;
    private int selectedResolutionWidth;
    private int selectedResolutionHeight;
    private int lastLayoutWidth;
    private int lastLayoutHeight;
    private int lastTileSelectFrame = -1;
    private TileView lastTileSelectFrameTile;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartGameAutomatically()
    {
        if (FindObjectOfType<LinkLinkGame>() != null)
        {
            return;
        }

        var runner = new GameObject("Link Link Game");
        runner.AddComponent<LinkLinkGame>();
    }

    private void Start()
    {
        ConfigureMobileRuntime();
        LoadSettings();
        ApplyLoadedDisplaySettings();
        InitializeAudio();
        CreateEventSystemIfNeeded();
        BuildInterface();
        NewGame(6, 8, 12);
    }

    private void Update()
    {
        HandleHotkeys();

        if (!Application.isMobilePlatform && Input.GetKeyDown(KeyCode.F11))
        {
            ToggleFullScreenMode();
        }

        if (Input.GetKeyDown(KeyCode.Escape) && (Application.isMobilePlatform || HotkeyOn(0)))
        {
            if (CloseTopPanel())
            {
                return;
            }

            if (Application.isMobilePlatform)
            {
                ShowExitConfirmation();
                return;
            }
        }

        if (!Application.isMobilePlatform && Input.GetMouseButtonDown(1) && HotkeyOn(0))
        {
            if (CloseTopPopupPanel())
            {
                return;
            }
        }

        if (!Application.isMobilePlatform && Input.GetKeyDown(KeyCode.Escape) && Screen.fullScreen)
        {
            Screen.fullScreen = false;
            Screen.fullScreenMode = FullScreenMode.Windowed;
            SaveSettings();
            UpdateSettingsSummary();
        }

        if (Input.touchCount > 0)
        {
            UpdateTouchInput();
        }
        else
        {
            UpdatePredictedTile();
            lastMousePosition = Input.mousePosition;
        }

        if (watchActive)
        {
            if (AllCompetitorsFinished())
            {
                ExitWatch();
            }
            else
            {
                RenderWatch();
            }
        }

        if (Screen.width != lastLayoutWidth || Screen.height != lastLayoutHeight)
        {
            ApplyResponsiveLayout();
        }
    }

    private void BuildInterface()
    {
        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.transform.SetParent(transform, false);

        var canvasComponent = canvas.GetComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;

        canvasScaler = canvas.GetComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1280, 720);
        canvasScaler.matchWidthOrHeight = 0.5f;

        var root = CreatePanel("Game Root", canvas.transform, new Color(0.11f, 0.13f, 0.16f));
        Stretch(root.rectTransform);

        titleText = CreateText("Title", root.transform, "连连看", 42, FontStyle.Bold, Color.white);
        titleRect = titleText.rectTransform;
        SetAnchor(titleRect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        titleRect.anchoredPosition = new Vector2(0, -28);
        titleRect.sizeDelta = new Vector2(360, 56);

        statusText = CreateText("Status", root.transform, "选择两个相同符号，路径转弯不超过两次即可消除。", 20, FontStyle.Normal, new Color(0.86f, 0.90f, 0.95f));
        statusRect = statusText.rectTransform;
        SetAnchor(statusRect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        statusRect.anchoredPosition = new Vector2(0, -72);
        statusRect.sizeDelta = new Vector2(880, 34);

        var stats = CreatePanel("Stats", root.transform, new Color(0.16f, 0.18f, 0.22f));
        statsRect = stats.rectTransform;
        SetAnchor(statsRect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        statsRect.anchoredPosition = new Vector2(0, -116);
        statsRect.sizeDelta = new Vector2(760, 46);

        var statsLayout = stats.gameObject.AddComponent<HorizontalLayoutGroup>();
        statsLayout.childAlignment = TextAnchor.MiddleCenter;
        statsLayout.spacing = 14;
        statsLayout.padding = new RectOffset(14, 14, 6, 6);
        statsLayout.childForceExpandWidth = true;

        movesText = CreateText("Moves", stats.transform, string.Empty, 17, FontStyle.Bold, Color.white);
        matchText = CreateText("Matches", stats.transform, string.Empty, 17, FontStyle.Bold, Color.white);
        scoreText = CreateText("Score", stats.transform, string.Empty, 17, FontStyle.Bold, Color.white);
        helpText = CreateText("Help", stats.transform, string.Empty, 17, FontStyle.Bold, Color.white);

        var controls = CreatePanel("Controls", root.transform, new Color(0.13f, 0.15f, 0.18f));
        controlsRect = controls.rectTransform;
        SetAnchor(controlsRect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        controlsRect.anchoredPosition = new Vector2(0, -168);
        controlsRect.sizeDelta = new Vector2(1080, 46);

        var controlsLayout = controls.gameObject.AddComponent<HorizontalLayoutGroup>();
        controlsLayout.childAlignment = TextAnchor.MiddleCenter;
        controlsLayout.spacing = 10;
        controlsLayout.padding = new RectOffset(12, 12, 6, 6);
        controlsLayout.childForceExpandWidth = true;

        startButton = CreateButton("Start", controls.transform, "开始", new Color(0.20f, 0.58f, 0.36f));
        startButton.onClick.AddListener(StartRound);
        startButtonLabel = startButton.GetComponentInChildren<Text>();

        pauseButton = CreateButton("Pause", controls.transform, "暂停", new Color(0.42f, 0.44f, 0.52f));
        pauseButton.onClick.AddListener(TogglePauseRound);
        pauseButtonLabel = pauseButton.GetComponentInChildren<Text>();

        hintButton = CreateButton("Hint", controls.transform, "提示", new Color(0.28f, 0.58f, 0.80f));
        hintButton.onClick.AddListener(UseHint);

        shuffleButton = CreateButton("Shuffle", controls.transform, "刷新", new Color(0.50f, 0.42f, 0.78f));
        shuffleButton.onClick.AddListener(UseShuffle);

        autoSolveButton = CreateButton("Auto Solve", controls.transform, "代打", new Color(0.58f, 0.30f, 0.30f));
        autoSolveButton.onClick.AddListener(StartAutoSolve);

        replayButton = CreateButton("Replay", controls.transform, "复盘", new Color(0.25f, 0.36f, 0.62f));
        replayButton.onClick.AddListener(ToggleReplayToolbar);

        settingsButton = CreateButton("Settings", controls.transform, "设置", new Color(0.20f, 0.42f, 0.48f));
        settingsButton.onClick.AddListener(ToggleSettingsPanel);

        var replayInfoPanel = CreatePanel("Replay Info", root.transform, new Color(0.12f, 0.15f, 0.20f, 0.94f));
        replayInfoObject = replayInfoPanel.gameObject;
        replayInfoRect = replayInfoPanel.rectTransform;
        SetAnchor(replayInfoRect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        replayInfoRect.anchoredPosition = new Vector2(330, -92);
        replayInfoRect.sizeDelta = new Vector2(410, 60);
        replayInfoText = CreateText("Replay Info Text", replayInfoPanel.transform, string.Empty, 14, FontStyle.Normal, new Color(0.92f, 0.95f, 1f));
        Stretch(replayInfoText.rectTransform);
        replayInfoText.rectTransform.offsetMin = new Vector2(12, 8);
        replayInfoText.rectTransform.offsetMax = new Vector2(-12, -8);
        replayInfoText.alignment = TextAnchor.MiddleLeft;
        replayInfoObject.SetActive(false);

        var sidePanel = CreatePanel("Competitors", root.transform, new Color(0.14f, 0.16f, 0.20f));
        sidePanelObject = sidePanel.gameObject;
        sidePanelRect = sidePanel.rectTransform;
        var sidePanelCanvasGroup = sidePanelObject.AddComponent<CanvasGroup>();
        sidePanelCanvasGroup.blocksRaycasts = true;
        SetAnchor(sidePanelRect, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f));
        sidePanelRect.anchoredPosition = new Vector2(-18, -214);
        sidePanelRect.sizeDelta = new Vector2(260, 300);

        competitorText = CreateText("Competitor Text", sidePanel.transform, string.Empty, 1, FontStyle.Normal, Color.clear);
        SetAnchor(competitorText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        competitorText.rectTransform.anchoredPosition = new Vector2(0, 0);
        competitorText.rectTransform.sizeDelta = new Vector2(-18, 0);
        competitorText.alignment = TextAnchor.UpperLeft;

        resultText = CreateText("Result Text", sidePanel.transform, string.Empty, 12, FontStyle.Normal, new Color(0.90f, 0.93f, 0.96f));
        SetAnchor(resultText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        resultText.rectTransform.offsetMin = new Vector2(10, 10);
        resultText.rectTransform.offsetMax = new Vector2(-10, -92);
        resultText.alignment = TextAnchor.UpperLeft;

        leaderboardButtonsPanel = new GameObject("Leaderboard Buttons", typeof(RectTransform), typeof(GridLayoutGroup)).GetComponent<RectTransform>();
        leaderboardButtonsPanel.SetParent(sidePanel.transform, false);
        SetAnchor(leaderboardButtonsPanel, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        leaderboardButtonsPanel.anchoredPosition = new Vector2(0, -6);
        leaderboardButtonsPanel.sizeDelta = new Vector2(-16, 70);
        var leaderboardLayout = leaderboardButtonsPanel.GetComponent<GridLayoutGroup>();
        leaderboardLayout.cellSize = new Vector2(150, 28);
        leaderboardLayout.spacing = new Vector2(6, 5);
        leaderboardLayout.padding = new RectOffset(8, 8, 8, 8);
        leaderboardLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        leaderboardLayout.constraintCount = 2;
        CreateButton("Leaderboard Live", leaderboardButtonsPanel, "实时", new Color(0.18f, 0.34f, 0.48f)).onClick.AddListener(() => SetLeaderboardMode(0));
        CreateButton("Leaderboard Speed", leaderboardButtonsPanel, "时间榜", new Color(0.18f, 0.34f, 0.48f)).onClick.AddListener(() => SetLeaderboardMode(1));
        CreateButton("Leaderboard Score", leaderboardButtonsPanel, "积分榜", new Color(0.18f, 0.34f, 0.48f)).onClick.AddListener(() => SetLeaderboardMode(2));
        CreateButton("Leaderboard Combined", leaderboardButtonsPanel, "综合榜", new Color(0.18f, 0.34f, 0.48f)).onClick.AddListener(() => SetLeaderboardMode(3));

        reviewButtonsPanel = new GameObject("Review Buttons", typeof(RectTransform), typeof(Image), typeof(GridLayoutGroup)).GetComponent<RectTransform>();
        reviewButtonsPanel.SetParent(root.transform, false);
        SetAnchor(reviewButtonsPanel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        reviewButtonsPanel.anchoredPosition = new Vector2(335, -116);
        reviewButtonsPanel.sizeDelta = new Vector2(360, 0);
        var reviewBackground = reviewButtonsPanel.GetComponent<Image>();
        reviewBackground.color = new Color(0.10f, 0.13f, 0.18f, 0.96f);
        var reviewLayout = reviewButtonsPanel.GetComponent<GridLayoutGroup>();
        reviewLayout.cellSize = new Vector2(82, 28);
        reviewLayout.spacing = new Vector2(5, 5);
        reviewLayout.padding = new RectOffset(8, 8, 8, 8);
        reviewLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        reviewLayout.constraintCount = 4;
        reviewButtonsPanel.gameObject.SetActive(false);

        settingsPanel = CreatePanel("Settings Panel", root.transform, new Color(0.08f, 0.10f, 0.13f, 0.96f)).gameObject;
        var settingsRect = settingsPanel.GetComponent<RectTransform>();
        SetAnchor(settingsRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        settingsRect.anchoredPosition = new Vector2(0, -28);
        settingsRect.sizeDelta = new Vector2(650, 520);

        var settingsTitle = CreateText("Settings Title", settingsPanel.transform, "设置", 30, FontStyle.Bold, Color.white);
        SetAnchor(settingsTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        settingsTitle.rectTransform.anchoredPosition = new Vector2(0, -30);
        settingsTitle.rectTransform.sizeDelta = new Vector2(300, 44);

        var settingsCloseButton = CreateButton("Settings X", settingsPanel.transform, "X", new Color(0.55f, 0.20f, 0.24f));
        var settingsCloseRect = settingsCloseButton.GetComponent<RectTransform>();
        SetAnchor(settingsCloseRect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f));
        settingsCloseRect.anchoredPosition = new Vector2(-16, -16);
        settingsCloseRect.sizeDelta = new Vector2(44, 34);
        settingsCloseButton.onClick.AddListener(CloseSettingsPanel);

        settingsSummaryText = CreateText("Settings Summary", settingsPanel.transform, string.Empty, 16, FontStyle.Normal, new Color(0.88f, 0.92f, 0.96f));
        SetAnchor(settingsSummaryText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        settingsSummaryText.rectTransform.anchoredPosition = new Vector2(0, -72);
        settingsSummaryText.rectTransform.sizeDelta = new Vector2(500, 36);

        var settingsScrollObject = new GameObject("Settings Scroll", typeof(RectTransform), typeof(ScrollRect));
        settingsScrollObject.transform.SetParent(settingsPanel.transform, false);
        var settingsScrollRect = settingsScrollObject.GetComponent<RectTransform>();
        SetAnchor(settingsScrollRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        settingsScrollRect.anchoredPosition = new Vector2(0, -52);
        settingsScrollRect.sizeDelta = new Vector2(580, 330);

        var settingsViewport = CreatePanel("Settings Viewport", settingsScrollObject.transform, new Color(0.08f, 0.10f, 0.13f, 0.15f)).rectTransform;
        Stretch(settingsViewport);
        var viewportMask = settingsViewport.gameObject.AddComponent<Mask>();
        viewportMask.showMaskGraphic = false;

        var settingsContent = new GameObject("Settings Content", typeof(RectTransform), typeof(VerticalLayoutGroup)).GetComponent<RectTransform>();
        settingsContent.SetParent(settingsViewport, false);
        SetAnchor(settingsContent, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        settingsContent.anchoredPosition = Vector2.zero;
        settingsContent.sizeDelta = new Vector2(0, 740);

        var settingsContentLayout = settingsContent.GetComponent<VerticalLayoutGroup>();
        settingsContentLayout.padding = new RectOffset(8, 8, 8, 16);
        settingsContentLayout.spacing = 12;
        settingsContentLayout.childForceExpandWidth = true;
        settingsContentLayout.childForceExpandHeight = false;

        var settingsScroll = settingsScrollObject.GetComponent<ScrollRect>();
        settingsScroll.viewport = settingsViewport;
        settingsScroll.content = settingsContent;
        settingsScroll.horizontal = false;
        settingsScroll.vertical = true;
        settingsScroll.movementType = ScrollRect.MovementType.Clamped;
        settingsScroll.scrollSensitivity = 26f;
        settingsScroll.verticalScrollbar = CreateVerticalScrollbar("Settings Scrollbar", settingsScrollObject.transform);
        settingsScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        settingsScroll.verticalScrollbarSpacing = -2f;

        var gameSettings = CreateSettingsSection(settingsContent, "游戏难度");
        CreateButton("Settings Easy", gameSettings, "简单", new Color(0.32f, 0.58f, 0.36f)).onClick.AddListener(() => RestartGame(6, 8, 12));
        CreateButton("Settings Normal", gameSettings, "普通", new Color(0.72f, 0.52f, 0.24f)).onClick.AddListener(() => RestartGame(7, 10, 18));
        CreateButton("Settings Hard", gameSettings, "困难", new Color(0.72f, 0.32f, 0.32f)).onClick.AddListener(() => RestartGame(8, 12, 36));
        CreateButton("Settings Restart", gameSettings, "重开", new Color(0.24f, 0.50f, 0.86f)).onClick.AddListener(RestartCurrentGame);
        FitSettingsSection(gameSettings);

        var frameSettings = CreateSettingsSection(settingsContent, "帧率设置");
        CreateButton("Settings 30", frameSettings, "30帧", new Color(0.26f, 0.38f, 0.52f)).onClick.AddListener(() => ApplyFrameRate(30));
        CreateButton("Settings 60", frameSettings, "60帧", new Color(0.26f, 0.38f, 0.52f)).onClick.AddListener(() => ApplyFrameRate(60));
        CreateButton("Settings 120", frameSettings, "120帧", new Color(0.26f, 0.38f, 0.52f)).onClick.AddListener(() => ApplyFrameRate(120));
        CreateButton("Settings 144", frameSettings, "144帧", new Color(0.26f, 0.38f, 0.52f)).onClick.AddListener(() => ApplyFrameRate(144));
        CreateButton("Settings Unlimited", frameSettings, "无上限", new Color(0.42f, 0.30f, 0.56f)).onClick.AddListener(() => ApplyFrameRate(-1));
        CreateButton("Settings VSyncOff", frameSettings, "关闭垂直同步", new Color(0.42f, 0.30f, 0.56f)).onClick.AddListener(() => ApplyVSync(false));
        CreateButton("Settings VSyncOn", frameSettings, "开启垂直同步", new Color(0.42f, 0.30f, 0.56f)).onClick.AddListener(() => ApplyVSync(true));
        FitSettingsSection(frameSettings);

        var displaySettings = CreateSettingsSection(settingsContent, "显示与分辨率");
        CreateButton("Settings Fullscreen", displaySettings, "全屏切换", new Color(0.20f, 0.42f, 0.48f)).onClick.AddListener(ToggleFullScreenMode);
        CreateButton("Settings 720p", displaySettings, "1280x720", new Color(0.30f, 0.42f, 0.50f)).onClick.AddListener(() => ApplyResolution(1280, 720));
        CreateButton("Settings 900p", displaySettings, "1600x900", new Color(0.30f, 0.42f, 0.50f)).onClick.AddListener(() => ApplyResolution(1600, 900));
        CreateButton("Settings 1080p", displaySettings, "1920x1080", new Color(0.30f, 0.42f, 0.50f)).onClick.AddListener(() => ApplyResolution(1920, 1080));
        CreateButton("Settings 1440p", displaySettings, "2560x1440", new Color(0.30f, 0.42f, 0.50f)).onClick.AddListener(() => ApplyResolution(2560, 1440));
        CreateButton("Settings 4K", displaySettings, "3840x2160", new Color(0.30f, 0.42f, 0.50f)).onClick.AddListener(() => ApplyResolution(3840, 2160));
        FitSettingsSection(displaySettings);

        var aiSettings = CreateSettingsSection(settingsContent, "AI对手竞技");
        CreateButton("Settings AINovice", aiSettings, "新手AI", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(() => ToggleAiOpponent(0));
        CreateButton("Settings AISkilled", aiSettings, "熟练AI", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(() => ToggleAiOpponent(1));
        CreateButton("Settings AIMaster", aiSettings, "高手AI", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(() => ToggleAiOpponent(2));
        CreateButton("Settings MasterSpeed", aiSettings, "高手速度特长", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(() => ToggleMasterTrait(0));
        CreateButton("Settings MasterScore", aiSettings, "高手积分特长", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(() => ToggleMasterTrait(1));
        CreateButton("Settings WaitSlowAi", aiSettings, "观战等待AI", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(ToggleWaitForSlowAi);
        CreateButton("Settings AIShow", aiSettings, "显示AI面板", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(() => ApplyAiPanelVisible(true));
        CreateButton("Settings AIHide", aiSettings, "隐藏AI面板", new Color(0.36f, 0.42f, 0.48f)).onClick.AddListener(() => ApplyAiPanelVisible(false));
        FitSettingsSection(aiSettings);

        var historySettings = CreateSettingsSection(settingsContent, "历史记录");
        CreateButton("History Solo Easy", historySettings, "个人简单", new Color(0.28f, 0.42f, 0.52f)).onClick.AddListener(() => ShowHistory("solo", "简单"));
        CreateButton("History Solo Normal", historySettings, "个人普通", new Color(0.28f, 0.42f, 0.52f)).onClick.AddListener(() => ShowHistory("solo", "普通"));
        CreateButton("History Solo Hard", historySettings, "个人困难", new Color(0.28f, 0.42f, 0.52f)).onClick.AddListener(() => ShowHistory("solo", "困难"));
        CreateButton("History Versus Easy", historySettings, "对战简单", new Color(0.32f, 0.38f, 0.56f)).onClick.AddListener(() => ShowHistory("versus", "简单"));
        CreateButton("History Versus Normal", historySettings, "对战普通", new Color(0.32f, 0.38f, 0.56f)).onClick.AddListener(() => ShowHistory("versus", "普通"));
        CreateButton("History Versus Hard", historySettings, "对战困难", new Color(0.32f, 0.38f, 0.56f)).onClick.AddListener(() => ShowHistory("versus", "困难"));
        CreateButton("History Valid Only", historySettings, "历史记录范围", new Color(0.42f, 0.38f, 0.52f)).onClick.AddListener(ToggleOnlyRecordValidHistory);
        CreateButton("History Clear All", historySettings, "清空记录", new Color(0.58f, 0.18f, 0.18f)).onClick.AddListener(RequestClearAllHistory);
        FitSettingsSection(historySettings);

        var miscSettings = CreateSettingsSection(settingsContent, "杂项");
        CreateButton("Settings Score Adjust", miscSettings, "综合榜算法", new Color(0.36f, 0.36f, 0.52f)).onClick.AddListener(RequestToggleScoreAdjustment);
        CreateButton("Settings Hotkeys", miscSettings, "快捷键设置", new Color(0.30f, 0.42f, 0.56f)).onClick.AddListener(ShowHotkeyPanel);
        allAiToggleButton = CreateButton("Settings All AI", miscSettings, string.Empty, new Color(0.32f, 0.42f, 0.48f));
        allAiToggleButton.onClick.AddListener(ToggleAllAiOpponents);
        frameQualityToggleButton = CreateButton("Settings Frame Quality", miscSettings, string.Empty, new Color(0.32f, 0.42f, 0.56f));
        frameQualityToggleButton.onClick.AddListener(ToggleFrameQualityMode);
        FitSettingsSection(miscSettings);

        var soundSettings = CreateSettingsSection(settingsContent, "音效设置");
        soundToggleButton = CreateButton("Settings Sound", soundSettings, string.Empty, new Color(0.30f, 0.42f, 0.56f));
        soundToggleButton.onClick.AddListener(ToggleSoundEnabled);
        soundVolumeButton = CreateButton("Settings Sound Volume", soundSettings, string.Empty, new Color(0.30f, 0.42f, 0.56f));
        soundVolumeButton.onClick.AddListener(CycleSoundVolume);
        CreateButton("Settings Sound Test", soundSettings, "试听音效", new Color(0.30f, 0.42f, 0.56f)).onClick.AddListener(TestSoundEffects);
        FitSettingsSection(soundSettings);

        var saveSettings = CreateSettingsSection(settingsContent, "保存与返回");
        CreateButton("Settings Save", saveSettings, "保存设置", new Color(0.38f, 0.40f, 0.46f)).onClick.AddListener(SaveSettings);
        CreateButton("Settings Close", saveSettings, "返回", new Color(0.38f, 0.40f, 0.46f)).onClick.AddListener(CloseSettingsPanel);
        CreateButton("Settings Exit", saveSettings, "退出游戏", new Color(0.65f, 0.18f, 0.18f)).onClick.AddListener(ShowExitConfirmation);
        FitSettingsSection(saveSettings);
        FitSettingsContent(settingsContent);

        settingsPanel.SetActive(false);
        if (exitConfirmPanel != null)
{
    exitConfirmPanel.SetActive(false);
}
        UpdateSettingsSummary();

        historyPanel = CreatePanel("History Panel", root.transform, new Color(0.07f, 0.09f, 0.12f, 0.97f)).gameObject;
        historyPanelRect = historyPanel.GetComponent<RectTransform>();
        SetAnchor(historyPanelRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        historyPanelRect.anchoredPosition = Vector2.zero;
        historyPanelRect.sizeDelta = new Vector2(760, 520);
        historyTitleText = CreateText("History Title", historyPanel.transform, "历史记录", 28, FontStyle.Bold, Color.white);
        SetAnchor(historyTitleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        historyTitleText.rectTransform.anchoredPosition = new Vector2(0, -32);
        historyTitleText.rectTransform.sizeDelta = new Vector2(360, 42);

        var historyScrollObject = new GameObject("History Scroll", typeof(RectTransform), typeof(ScrollRect));
        historyScrollObject.transform.SetParent(historyPanel.transform, false);
        var historyScrollRect = historyScrollObject.GetComponent<RectTransform>();
        SetAnchor(historyScrollRect, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        historyScrollRect.offsetMin = new Vector2(24, 86);
        historyScrollRect.offsetMax = new Vector2(-24, -74);
        var historyViewport = CreatePanel("History Viewport", historyScrollObject.transform, new Color(0.08f, 0.10f, 0.13f, 0.18f)).rectTransform;
        Stretch(historyViewport);
        var historyMask = historyViewport.gameObject.AddComponent<Mask>();
        historyMask.showMaskGraphic = false;
        historyListContent = new GameObject("History List", typeof(RectTransform), typeof(VerticalLayoutGroup)).GetComponent<RectTransform>();
        historyListContent.SetParent(historyViewport, false);
        SetAnchor(historyListContent, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        historyListContent.anchoredPosition = Vector2.zero;
        var historyListLayout = historyListContent.GetComponent<VerticalLayoutGroup>();
        historyListLayout.padding = new RectOffset(4, 18, 4, 12);
        historyListLayout.spacing = 6;
        historyListLayout.childForceExpandWidth = true;
        historyListLayout.childForceExpandHeight = false;
        var historyScroll = historyScrollObject.GetComponent<ScrollRect>();
        historyScroll.viewport = historyViewport;
        historyScroll.content = historyListContent;
        historyScroll.horizontal = false;
        historyScroll.vertical = true;
        historyScroll.movementType = ScrollRect.MovementType.Clamped;
        historyScroll.scrollSensitivity = 26f;
        historyScroll.verticalScrollbar = CreateVerticalScrollbar("History Scrollbar", historyScrollObject.transform);
        historyScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        historyScroll.verticalScrollbarSpacing = -2f;

        var historyCloseButton = CreateButton("History Close", historyPanel.transform, "X", new Color(0.55f, 0.20f, 0.24f));
        var historyCloseRect = historyCloseButton.GetComponent<RectTransform>();
        SetAnchor(historyCloseRect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f));
        historyCloseRect.anchoredPosition = new Vector2(-16, -16);
        historyCloseRect.sizeDelta = new Vector2(44, 34);
        historyCloseButton.onClick.AddListener(CloseHistoryPanel);
        var historyDeleteButton = CreateButton("History Delete Selected", historyPanel.transform, "删除选中", new Color(0.55f, 0.32f, 0.24f));
        var historyDeleteRect = historyDeleteButton.GetComponent<RectTransform>();
        SetAnchor(historyDeleteRect, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f));
        historyDeleteRect.anchoredPosition = new Vector2(118, 34);
        historyDeleteRect.sizeDelta = new Vector2(150, 38);
        historyDeleteButton.onClick.AddListener(RequestDeleteSelectedHistory);
        var historyClearButton = CreateButton("History Clear Current", historyPanel.transform, "删除全部", new Color(0.55f, 0.22f, 0.22f));
        var historyClearRect = historyClearButton.GetComponent<RectTransform>();
        SetAnchor(historyClearRect, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f));
        historyClearRect.anchoredPosition = new Vector2(288, 34);
        historyClearRect.sizeDelta = new Vector2(150, 38);
        historyClearButton.onClick.AddListener(RequestClearCurrentHistory);
        historyPanel.SetActive(false);

        var boardPanel = CreatePanel("Board", root.transform, new Color(0.18f, 0.20f, 0.24f));
        boardRect = boardPanel.rectTransform;
        SetAnchor(boardRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        boardRect.anchoredPosition = new Vector2(-135, -122);

        boardLayout = boardPanel.gameObject.AddComponent<GridLayoutGroup>();
        boardLayout.cellSize = new Vector2(currentCellSize, currentCellSize);
        boardLayout.spacing = new Vector2(currentCellSpacing, currentCellSpacing);
        boardLayout.padding = new RectOffset((int)currentBoardPadding, (int)currentBoardPadding, (int)currentBoardPadding, (int)currentBoardPadding);
        boardLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;

        pathLayer = new GameObject("Path Layer", typeof(RectTransform), typeof(LayoutElement)).GetComponent<RectTransform>();
        pathLayer.SetParent(boardPanel.transform, false);
        pathLayer.GetComponent<LayoutElement>().ignoreLayout = true;
        Stretch(pathLayer);
        pathLayer.SetAsLastSibling();

        var replayStage = CreatePanel("Replay Stage", root.transform, new Color(0.10f, 0.12f, 0.15f, 0.96f));
        replayStageObject = replayStage.gameObject;
        replayStageRect = replayStage.rectTransform;
        SetAnchor(replayStageRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        replayStageRect.anchoredPosition = new Vector2(-115, -122);
        replayStageRect.sizeDelta = new Vector2(780, 420);
        replayStageObject.SetActive(false);

        exitConfirmPanel =
    CreatePanel(
        "Exit Confirm Panel",
        root.transform,
        new Color(0.06f, 0.06f, 0.08f, 0.95f)
    ).gameObject;

        var confirmRect =
            exitConfirmPanel.GetComponent<RectTransform>();

        SetAnchor(
            confirmRect,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f)
        );

        confirmRect.anchoredPosition =
            Vector2.zero;

        confirmRect.sizeDelta =
            new Vector2(420, 220);

        var title =
            CreateText(
                "Confirm Title",
                exitConfirmPanel.transform,
                "确认退出",
                22,
                FontStyle.Bold,
                Color.white
            );
        var confirmTitleRect = title.rectTransform;
        SetAnchor(confirmTitleRect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        confirmTitleRect.anchoredPosition = new Vector2(0, -34);
        confirmTitleRect.sizeDelta = new Vector2(300, 36);

        var msg =
            CreateText(
                "Confirm Msg",
                exitConfirmPanel.transform,
                "确定要退出游戏吗？",
                18,
                FontStyle.Normal,
                Color.white
            );
        var msgRect = msg.rectTransform;
        SetAnchor(msgRect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        msgRect.anchoredPosition = new Vector2(0, -82);
        msgRect.sizeDelta = new Vector2(360, 34);

        var yes =
            CreateButton(
                "Confirm Yes",
                exitConfirmPanel.transform,
                "是",
                new Color(0.22f, 0.42f, 0.68f)
            );
        var yesRect = yes.GetComponent<RectTransform>();
        SetAnchor(yesRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
        yesRect.anchoredPosition = new Vector2(-90, 38);
        yesRect.sizeDelta = new Vector2(130, 42);

        yes.onClick.AddListener(() =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
        });

        var no =
            CreateButton(
                "Confirm No",
                exitConfirmPanel.transform,
                "否",
                Color.gray
            );
        var noRect = no.GetComponent<RectTransform>();
        SetAnchor(noRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
        noRect.anchoredPosition = new Vector2(90, 38);
        noRect.sizeDelta = new Vector2(130, 42);

        no.onClick.AddListener(() =>
        {
            exitConfirmPanel.SetActive(false);
        });

        exitConfirmPanel.SetActive(false);

        historyDeleteConfirmPanel = CreatePanel("History Delete Confirm Panel", root.transform, new Color(0.06f, 0.06f, 0.08f, 0.96f)).gameObject;
        var historyConfirmRect = historyDeleteConfirmPanel.GetComponent<RectTransform>();
        SetAnchor(historyConfirmRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        historyConfirmRect.anchoredPosition = Vector2.zero;
        historyConfirmRect.sizeDelta = new Vector2(420, 220);
        historyDeleteConfirmTitleText = CreateText("History Delete Confirm Title", historyDeleteConfirmPanel.transform, "确认删除", 22, FontStyle.Bold, Color.white);
        SetAnchor(historyDeleteConfirmTitleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        historyDeleteConfirmTitleText.rectTransform.anchoredPosition = new Vector2(0, -34);
        historyDeleteConfirmTitleText.rectTransform.sizeDelta = new Vector2(300, 36);
        historyDeleteConfirmText = CreateText("History Delete Confirm Msg", historyDeleteConfirmPanel.transform, "确定要删除记录吗？", 17, FontStyle.Normal, Color.white);
        SetAnchor(historyDeleteConfirmText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        historyDeleteConfirmText.rectTransform.anchoredPosition = new Vector2(0, -84);
        historyDeleteConfirmText.rectTransform.sizeDelta = new Vector2(360, 44);
        var historyConfirmYes = CreateButton("History Delete Yes", historyDeleteConfirmPanel.transform, "是", new Color(0.65f, 0.18f, 0.18f));
        var historyConfirmYesRect = historyConfirmYes.GetComponent<RectTransform>();
        SetAnchor(historyConfirmYesRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
        historyConfirmYesRect.anchoredPosition = new Vector2(-90, 38);
        historyConfirmYesRect.sizeDelta = new Vector2(130, 42);
        historyConfirmYes.onClick.AddListener(ConfirmHistoryDelete);
        var historyConfirmNo = CreateButton("History Delete No", historyDeleteConfirmPanel.transform, "否", Color.gray);
        var historyConfirmNoRect = historyConfirmNo.GetComponent<RectTransform>();
        SetAnchor(historyConfirmNoRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
        historyConfirmNoRect.anchoredPosition = new Vector2(90, 38);
        historyConfirmNoRect.sizeDelta = new Vector2(130, 42);
        historyConfirmNo.onClick.AddListener(() => historyDeleteConfirmPanel.SetActive(false));
        historyDeleteConfirmPanel.SetActive(false);

        hotkeyPanel = CreatePanel("Hotkey Panel", root.transform, new Color(0.07f, 0.09f, 0.12f, 0.97f)).gameObject;
        var hotkeyRect = hotkeyPanel.GetComponent<RectTransform>();
        SetAnchor(hotkeyRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        hotkeyRect.anchoredPosition = Vector2.zero;
        hotkeyRect.sizeDelta = new Vector2(620, 520);
        var hotkeyTitle = CreateText("Hotkey Title", hotkeyPanel.transform, "快捷键设置", 26, FontStyle.Bold, Color.white);
        SetAnchor(hotkeyTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        hotkeyTitle.rectTransform.anchoredPosition = new Vector2(0, -32);
        hotkeyTitle.rectTransform.sizeDelta = new Vector2(360, 40);
        hotkeyStatusText = CreateText("Hotkey Status", hotkeyPanel.transform, "选择快捷键方案。", 15, FontStyle.Normal, new Color(0.86f, 0.92f, 0.98f));
        SetAnchor(hotkeyStatusText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
        hotkeyStatusText.rectTransform.anchoredPosition = new Vector2(0, -72);
        hotkeyStatusText.rectTransform.sizeDelta = new Vector2(520, 28);
        var hotkeyClose = CreateButton("Hotkey Close", hotkeyPanel.transform, "X", new Color(0.55f, 0.20f, 0.24f));
        var hotkeyCloseRect = hotkeyClose.GetComponent<RectTransform>();
        SetAnchor(hotkeyCloseRect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f));
        hotkeyCloseRect.anchoredPosition = new Vector2(-16, -16);
        hotkeyCloseRect.sizeDelta = new Vector2(44, 34);
        hotkeyClose.onClick.AddListener(CloseHotkeyOneLevel);
        var hotkeyScrollObject = new GameObject("Hotkey Scroll", typeof(RectTransform), typeof(ScrollRect));
        hotkeyScrollObject.transform.SetParent(hotkeyPanel.transform, false);
        var hotkeyScrollRect = hotkeyScrollObject.GetComponent<RectTransform>();
        SetAnchor(hotkeyScrollRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        hotkeyScrollRect.anchoredPosition = new Vector2(0, -52);
        hotkeyScrollRect.sizeDelta = new Vector2(570, 330);
        var hotkeyViewport = CreatePanel("Hotkey Viewport", hotkeyScrollObject.transform, new Color(0.08f, 0.10f, 0.13f, 0.18f)).rectTransform;
        Stretch(hotkeyViewport);
        var hotkeyMask = hotkeyViewport.gameObject.AddComponent<Mask>();
        hotkeyMask.showMaskGraphic = false;
        hotkeyCustomContent = new GameObject("Hotkey Custom Content", typeof(RectTransform), typeof(GridLayoutGroup)).GetComponent<RectTransform>();
        hotkeyCustomContent.SetParent(hotkeyViewport, false);
        SetAnchor(hotkeyCustomContent, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        hotkeyCustomContent.anchoredPosition = Vector2.zero;
        hotkeyCustomContent.sizeDelta = new Vector2(0, 360);
        var hotkeyGrid = hotkeyCustomContent.GetComponent<GridLayoutGroup>();
        hotkeyGrid.cellSize = new Vector2(260, 48);
        hotkeyGrid.spacing = new Vector2(12, 8);
        hotkeyGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        hotkeyGrid.constraintCount = 2;
        var hotkeyScroll = hotkeyScrollObject.GetComponent<ScrollRect>();
        hotkeyScroll.viewport = hotkeyViewport;
        hotkeyScroll.content = hotkeyCustomContent;
        hotkeyScroll.horizontal = false;
        hotkeyScroll.vertical = true;
        hotkeyScroll.movementType = ScrollRect.MovementType.Clamped;
        hotkeyScroll.scrollSensitivity = 26f;
        hotkeyScroll.verticalScrollbar = CreateVerticalScrollbar("Hotkey Scrollbar", hotkeyScrollObject.transform);
        hotkeyScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        hotkeyScroll.verticalScrollbarSpacing = -2f;
        CreateHotkeyMenuButtons();
        hotkeyPanel.SetActive(false);

        settingsPanel.transform.SetAsLastSibling();
        ApplyResponsiveLayout();
    }

    private void PositionBoardInPlayArea(float centerX, float topLimit, float bottomLimit)
    {
        if (boardRect == null)
        {
            return;
        }

        var halfHeight = boardRect.sizeDelta.y * 0.5f;
        var centerY = topLimit - halfHeight;
        if (centerY - halfHeight < bottomLimit)
        {
            centerY = (topLimit + bottomLimit) * 0.5f;
        }

        if (!Application.isMobilePlatform && rows >= 7)
        {
            centerY += currentCellSize + currentCellSpacing;
        }

        boardRect.anchoredPosition = new Vector2(centerX, centerY);
    }

    private void ConfigureMobileRuntime()
    {
        if (Application.isMobilePlatform)
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }

    private void ApplyResponsiveLayout()
    {
        lastLayoutWidth = Screen.width;
        lastLayoutHeight = Screen.height;
        if (canvasScaler == null || titleRect == null || boardRect == null)
        {
            return;
        }

        var portrait = Screen.height > Screen.width;
        var mobilePlatform = Application.isMobilePlatform;
        var compactLayout = mobilePlatform || Mathf.Min(Screen.width, Screen.height) <= 900;
        var showSidePanelNow = !mobilePlatform && (showAiPanelInGame || playerFinishTime > 0f || replaySelectorOpen || watchSelectorOpen || watchActive || replayActive);
        if (sidePanelObject != null)
        {
            sidePanelObject.SetActive(showSidePanelNow);
        }

        if (leaderboardButtonsPanel != null)
        {
            leaderboardButtonsPanel.gameObject.SetActive(showSidePanelNow && !replayActive);
        }

        if (replayInfoObject != null)
        {
            replayInfoObject.SetActive(false);
        }

        if (reviewButtonsPanel != null)
        {
            reviewButtonsPanel.gameObject.SetActive(!mobilePlatform && (replayActive || replaySelectorOpen || watchActive || watchSelectorOpen));
        }

        canvasScaler.referenceResolution = new Vector2(1280, 720);
        canvasScaler.matchWidthOrHeight = portrait ? 0f : 0.5f;

        if (mobilePlatform)
        {
            titleText.fontSize = portrait ? 30 : 26;
            statusText.fontSize = portrait ? 15 : 13;
            movesText.fontSize = 14;
            matchText.fontSize = 14;
            scoreText.fontSize = 14;
            helpText.fontSize = 14;

            titleRect.anchoredPosition = new Vector2(0, -10);
            titleRect.sizeDelta = new Vector2(300, 36);
            statusRect.anchoredPosition = new Vector2(0, -40);
            statusRect.sizeDelta = new Vector2(860, 24);
            statsRect.anchoredPosition = new Vector2(0, -70);
            statsRect.sizeDelta = new Vector2(880, 32);
            controlsRect.anchoredPosition = new Vector2(0, -106);
            controlsRect.sizeDelta = new Vector2(1120, 34);

            PositionBoardInPlayArea(0f, 178f, -350f);

            if (settingsPanel != null)
            {
                var settingsRect = settingsPanel.GetComponent<RectTransform>();
                settingsRect.sizeDelta = portrait ? new Vector2(560, 500) : new Vector2(760, 470);
                settingsRect.anchoredPosition = Vector2.zero;
            }

            if (portrait)
            {
                SetStatus("请将手机横放游玩，横屏后 UI 会自动变紧凑。");
            }

            return;
        }

        if (compactLayout)
        {
            titleText.fontSize = portrait ? 34 : 30;
            statusText.fontSize = portrait ? 17 : 15;
            movesText.fontSize = 15;
            matchText.fontSize = 15;
            scoreText.fontSize = 15;
            helpText.fontSize = 15;

            titleRect.anchoredPosition = new Vector2(0, -18);
            titleRect.sizeDelta = new Vector2(300, 44);
            statusRect.anchoredPosition = new Vector2(0, -54);
            statusRect.sizeDelta = new Vector2(760, 28);
            statsRect.anchoredPosition = new Vector2(0, -88);
            statsRect.sizeDelta = new Vector2(760, 38);
            controlsRect.anchoredPosition = new Vector2(0, -132);
            controlsRect.sizeDelta = new Vector2(1040, 40);

            PositionBoardInPlayArea(0f, 80f, -350f);

            if (sidePanelRect != null)
            {
                sidePanelRect.anchoredPosition = portrait ? new Vector2(-12, -235) : new Vector2(-14, -188);
                sidePanelRect.sizeDelta = portrait ? new Vector2(250, 220) : new Vector2(230, 250);
            }

            if (leaderboardButtonsPanel != null)
            {
                leaderboardButtonsPanel.anchoredPosition = new Vector2(0, -6);
                leaderboardButtonsPanel.sizeDelta = new Vector2(-12, 70);
                var leaderboardLayout = leaderboardButtonsPanel.GetComponent<GridLayoutGroup>();
                if (leaderboardLayout != null)
                {
                    leaderboardLayout.cellSize = new Vector2(102, 28);
                }
            }

            if (replayInfoRect != null)
            {
                replayInfoRect.anchoredPosition = new Vector2(0, -176);
                replayInfoRect.sizeDelta = new Vector2(520, 52);
            }

            if (reviewButtonsPanel != null)
            {
                reviewButtonsPanel.anchoredPosition = new Vector2(0, -102);
                reviewButtonsPanel.sizeDelta = new Vector2(340, reviewButtonsPanel.sizeDelta.y);
                var reviewLayout = reviewButtonsPanel.GetComponent<GridLayoutGroup>();
                if (reviewLayout != null)
                {
                    reviewLayout.cellSize = new Vector2(76, 28);
                    reviewLayout.constraintCount = 4;
                }
            }

            if (settingsPanel != null)
            {
                var settingsRect = settingsPanel.GetComponent<RectTransform>();
                settingsRect.sizeDelta = portrait ? new Vector2(560, 500) : new Vector2(620, 460);
                settingsRect.anchoredPosition = Vector2.zero;
            }

            if (portrait)
            {
                SetStatus("请将手机横放游玩，横屏后 UI 会自动变紧凑。");
            }
        }
        else
        {
            titleText.fontSize = 42;
            statusText.fontSize = 20;
            movesText.fontSize = 17;
            matchText.fontSize = 17;
            scoreText.fontSize = 17;
            helpText.fontSize = 17;
            titleRect.anchoredPosition = new Vector2(0, -28);
            titleRect.sizeDelta = new Vector2(360, 56);
            statusRect.anchoredPosition = new Vector2(0, -72);
            statusRect.sizeDelta = new Vector2(880, 34);
            statsRect.anchoredPosition = new Vector2(0, -116);
            statsRect.sizeDelta = new Vector2(760, 46);
            controlsRect.anchoredPosition = new Vector2(0, -168);
            controlsRect.sizeDelta = new Vector2(1080, 46);
            PositionBoardInPlayArea(showAiPanelInGame ? -135f : 0f, 80f, -350f);

            if (sidePanelRect != null)
            {
                sidePanelRect.anchoredPosition = new Vector2(-18, -238);
                sidePanelRect.sizeDelta = new Vector2(330, 430);
            }

            if (leaderboardButtonsPanel != null)
            {
                leaderboardButtonsPanel.anchoredPosition = new Vector2(0, -6);
                leaderboardButtonsPanel.sizeDelta = new Vector2(-16, 70);
                var leaderboardLayout = leaderboardButtonsPanel.GetComponent<GridLayoutGroup>();
                if (leaderboardLayout != null)
                {
                    leaderboardLayout.cellSize = new Vector2(150, 28);
                }
            }

            if (replayInfoRect != null)
            {
                replayInfoRect.anchoredPosition = new Vector2(335, -104);
                replayInfoRect.sizeDelta = new Vector2(420, 58);
            }

            if (reviewButtonsPanel != null)
            {
                reviewButtonsPanel.anchoredPosition = new Vector2(335, -116);
                reviewButtonsPanel.sizeDelta = new Vector2(360, reviewButtonsPanel.sizeDelta.y);
                var reviewLayout = reviewButtonsPanel.GetComponent<GridLayoutGroup>();
                if (reviewLayout != null)
                {
                    reviewLayout.cellSize = new Vector2(82, 28);
                    reviewLayout.constraintCount = 4;
                }
            }

            if (settingsPanel != null)
            {
                var settingsRect = settingsPanel.GetComponent<RectTransform>();
                settingsRect.sizeDelta = new Vector2(650, 520);
                settingsRect.anchoredPosition = new Vector2(0, -28);
            }
        }
    }

    private void NewGame(int newRows, int newColumns, int newTypes)
    {
        StopAllCoroutines();
        ClearPath();
        ClearPlaybackSurface(true);
        ClearPredictedTile();
        ClearSelection();

        rows = newRows;
        columns = newColumns;
        tileTypes = Mathf.Clamp(newTypes, 1, 36);
        currentDifficulty = GetDifficultyLabel(newRows, newColumns, newTypes);
        selectedTile = null;
        moves = 0;
        matches = 0;
        score = 0;
        combo = 0;
        lastPlayerMatchTime = 0f;
        gameStartTime = Time.time;
        pausedStartedAt = 0f;
        pausedTimeTotal = 0f;
        playerFinishTime = 0f;
        playerPathDistanceTotal = 0;
        playerMoves.Clear();
        playerBoardStates.Clear();
        playerTimeline.Clear();
        competitors.Clear();
        replaySubjects.Clear();
        replayActive = false;
        replayPlaying = false;
        replaySelectorOpen = false;
        watchActive = false;
        watchSelectorOpen = false;
        replayTime = 0f;
        replayDuration = 0f;
        replayRoutine = null;
        hintsLeft = MaxHelpUses;
        shufflesLeft = MaxHelpUses;
        inputLocked = true;
        pairRemovalRunning = false;
        settingsPausedRound = false;
        bufferedTiles.Clear();
        roundStarted = false;
        roundPaused = true;
        activeHint = false;
        aiFastSettlement = false;
        assistedRun = false;
        autoSolveRunning = false;
        historySaved = false;
        resultsShown = false;
        pathVersion = 0;

        SetupBoardObjects();
        FillNewBoard();
        EnsureSolvableBoard();
        initialBoardSnapshot = CopyBoard(board);
        playerBoardStates.Add(new BoardStateRecord(0f, CopyBoard(board)));
        RecordPlayerEvent("思考中", "开始观察棋盘");
        HideReviewControls();
        resultText.text = "准备阶段：讲完规则后点击开始。\n开始前 AI 不会行动，计时也不会启动。";
        ApplyAiPanelVisible(showAiPanelInGame);
        UpdateStats();
        SetStatus("准备阶段。点击开始后，玩家和 AI 会同时开始。");
    }

    private void RestartCurrentGame()
    {
        RestartGame(rows, columns, tileTypes);
    }

    private void RestartGame(int newRows, int newColumns, int newTypes)
    {
        NewGame(newRows, newColumns, newTypes);
        CloseSettingsPanel();
        SetStatus("已重开：当前局、观战、复盘和 AI 状态已清空。");
    }
    private void SetupBoardObjects()
    {
        CalculateBoardMetrics();
        var boardWidth = currentBoardPadding * 2f + columns * currentCellSize + (columns - 1) * currentCellSpacing;
        var boardHeight = currentBoardPadding * 2f + rows * currentCellSize + (rows - 1) * currentCellSpacing;
        boardRect.sizeDelta = new Vector2(boardWidth, boardHeight);
        boardLayout.cellSize = new Vector2(currentCellSize, currentCellSize);
        boardLayout.spacing = new Vector2(currentCellSpacing, currentCellSpacing);
        boardLayout.padding = new RectOffset((int)currentBoardPadding, (int)currentBoardPadding, (int)currentBoardPadding, (int)currentBoardPadding);
        boardLayout.constraintCount = columns;

        for (var i = boardRect.childCount - 1; i >= 0; i--)
        {
            var child = boardRect.GetChild(i);
            if (child != pathLayer)
            {
                Destroy(child.gameObject);
            }
        }

        tiles = new TileView[rows + 2, columns + 2];
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                tiles[row, column] = CreateTile(boardRect, row, column);
            }
        }

        pathLayer.SetAsLastSibling();
    }

    private void CalculateBoardMetrics()
    {
        currentCellSpacing = Mathf.Clamp(CellSpacing - Mathf.Max(0, columns - 8) * 0.45f, 4f, CellSpacing);
        currentBoardPadding = BoardPadding;

        var maxWidth = Application.isMobilePlatform ? 920f : (showAiPanelInGame ? 640f : 760f);
        var maxHeight = Application.isMobilePlatform ? 520f : 430f;
        if (Application.isMobilePlatform && Screen.height > Screen.width)
        {
            maxWidth = 620f;
            maxHeight = 760f;
        }
        if (Screen.height > 0 && Screen.width > 0)
        {
            var portrait = Screen.height > Screen.width;
            if (portrait)
            {
                maxWidth = 600f;
                maxHeight = 360f;
            }
        }

        var widthCell = (maxWidth - currentBoardPadding * 2f - (columns - 1) * currentCellSpacing) / columns;
        var heightCell = (maxHeight - currentBoardPadding * 2f - (rows - 1) * currentCellSpacing) / rows;
        currentCellSize = Mathf.Clamp(Mathf.Min(CellSize, widthCell, heightCell), Application.isMobilePlatform ? 38f : 34f, CellSize);
    }

    private void FillNewBoard()
    {
        board = new int[rows + 2, columns + 2];
        for (var row = 0; row < rows + 2; row++)
        {
            for (var column = 0; column < columns + 2; column++)
            {
                board[row, column] = -1;
            }
        }

        var values = CreateShuffledValues();
        var index = 0;
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                board[row, column] = values[index++];
                tiles[row, column].SetValue(board[row, column], tileColors[board[row, column] % tileColors.Length]);
            }
        }
    }

    private List<int> CreateShuffledValues()
    {
        var totalTiles = rows * columns;
        if (totalTiles % 2 == 1)
        {
            totalTiles--;
        }

        var values = new List<int>(totalTiles);
        for (var i = 0; i < totalTiles / 2; i++)
        {
            var value = i % tileTypes;
            values.Add(value);
            values.Add(value);
        }

        ShuffleList(values);
        return values;
    }

    private TileView CreateTile(Transform parent, int row, int column)
    {
        var button = CreateButton("Tile " + row + "," + column, parent, string.Empty, Color.white);
        var tile = button.gameObject.AddComponent<TileView>();
        tile.Setup(this, row, column, button);
        return tile;
    }

    private void SelectTile(TileView tile)
    {
        if (tile == null)
        {
            return;
        }

        if (Application.isMobilePlatform && Time.frameCount == lastTileSelectFrame && lastTileSelectFrameTile == tile)
        {
            return;
        }

        lastTileSelectFrame = Time.frameCount;
        lastTileSelectFrameTile = tile;

        if (!roundStarted || roundPaused || board[tile.Row, tile.Column] < 0)
        {
            return;
        }

        if (inputLocked)
        {
            BufferTileInput(tile);
            return;
        }

        ClearPath();

        if (selectedTile == null)
        {
            PlayGameSound(tileSelectClip);
            selectedTile = tile;
            tile.SetSelected(true);
            RecordPlayerEvent("选中第一块", "选中 (" + tile.Row + "," + tile.Column + ")，寻找配对");
            SetStatus("再选择一个相同符号。");
            return;
        }

        if (selectedTile == tile)
        {
            PlayUiSound(backClip);
            selectedTile.SetSelected(false);
            selectedTile = null;
            RecordPlayerEvent("思考中", "取消选择，重新观察");
            SetStatus("已取消选择。");
            return;
        }

        moves++;
        var path = FindPath(selectedTile.Row, selectedTile.Column, tile.Row, tile.Column);
        if (board[selectedTile.Row, selectedTile.Column] == board[tile.Row, tile.Column] && path != null)
        {
            StartCoroutine(RemovePairWithFeedback(selectedTile, tile, path));
        }
        else
        {
            PlayMatchErrorSound();
            combo = 0;
            lastPlayerMatchTime = 0f;
            RecordPlayerEvent("尝试失败", "尝试 (" + selectedTile.Row + "," + selectedTile.Column + ") 到 (" + tile.Row + "," + tile.Column + ")，未连通");
            selectedTile.SetSelected(false);
            selectedTile = tile;
            selectedTile.SetSelected(true);
            SetStatus("这两个还连不上，已改选当前方块。");
            UpdateStats();
        }
    }

    private IEnumerator RemovePairWithFeedback(TileView first, TileView second, List<Vector2Int> path)
    {
        pairRemovalRunning = true;
        inputLocked = true;
        ShowPath(path, false, 0.35f);
        PlayMatchSuccessSound();
        var gainedScore = AddPlayerScore(path);
        var snapshotBeforeMove = CopyBoard(board);

        board[first.Row, first.Column] = -1;
        board[second.Row, second.Column] = -1;
        ResolveHintIfMatched(first, second);
        var pathDistance = GetPathDistance(path);
        playerPathDistanceTotal += pathDistance;
        playerMoves.Add(new MoveRecord("玩家", first.Row, first.Column, second.Row, second.Column, pathDistance, gainedScore, ElapsedGameTime(), snapshotBeforeMove));
        RecordPlayerEvent("执行消除", "(" + first.Row + "," + first.Column + ") 到 (" + second.Row + "," + second.Column + ")，路长" + pathDistance + "，+" + gainedScore + "分");
        first.SetSelected(false);
        second.SetSelected(false);
        StartCoroutine(PlayShatter(first));
        StartCoroutine(PlayShatter(second));
        first.Clear();
        second.Clear();
        selectedTile = null;
        matches++;
        UpdateStats();

        yield return WaitForGameSeconds(0.38f);
        ClearPath();

        if (IsCleared())
        {
            playerFinishTime = ElapsedGameTime();
            RecordPlayerEvent("完成", "玩家完成棋盘，最终得分" + score);
            inputLocked = true;
            UpdateStats();
            if (competitors.Count == 0)
            {
                ShowFinalResults();
                inputLocked = false;
                UpdateStats();
                SetStatus("完成！可以查看成绩和复盘。");
            }
            else
            {
                aiFastSettlement = !waitForSlowAi;
                StartCoroutine(WaitForCompetitorsThenShowResults());
                SetStatus(waitForSlowAi ? "你已完成！正在观战 AI 自然完成。" : "你已完成！正在等待 AI 快速结算最终计时。");
            }
            yield break;
        }

        var possibleMove = FindFirstPossibleMove();
        if (possibleMove == null)
        {
            SetStatus("当前棋盘无解，已自动刷新。");
            yield return WaitForGameSeconds(0.35f);
            ShuffleRemainingTiles(false);
        }
        else
        {
            SetStatus("消除成功，+" + LastScore(path) + "分。继续找下一对！");
            RecordPlayerEvent("思考中", "继续寻找下一对");
        }

        pairRemovalRunning = false;
        inputLocked = roundPaused || autoSolveRunning;
        UpdateStats();
        ProcessBufferedInput();
    }

    private void ProcessBufferedInput()
    {
        var safety = 0;
        while (bufferedTiles.Count > 0 && roundStarted && !roundPaused && !inputLocked && safety < MaxBufferedInputs)
        {
            safety++;
            var tile = bufferedTiles.Dequeue();
            if (tile == null || board[tile.Row, tile.Column] < 0)
            {
                continue;
            }

            SelectTile(tile);
        }
    }

    private void BufferTileInput(TileView tile)
    {
        if (tile == null)
        {
            return;
        }

        while (bufferedTiles.Count >= MaxBufferedInputs)
        {
            bufferedTiles.Dequeue();
        }

        bufferedTiles.Enqueue(tile);
    }

    private int AddPlayerScore(List<Vector2Int> path)
    {
        var now = ElapsedGameTime();
        if (lastPlayerMatchTime <= 0f || now - lastPlayerMatchTime <= GetComboWindowSeconds())
        {
            combo++;
        }
        else
        {
            combo = 1;
        }

        lastPlayerMatchTime = now;
        var gained = ScoreForPath(path, combo);
        score += gained;
        return gained;
    }

    private int LastScore(List<Vector2Int> path)
    {
        return ScoreForPath(path, Mathf.Max(1, combo));
    }

    private int GetPathDistance(List<Vector2Int> path)
    {
        var distance = 0;
        for (var i = 1; i < path.Count; i++)
        {
            distance += Mathf.Abs(path[i].x - path[i - 1].x) + Mathf.Abs(path[i].y - path[i - 1].y);
        }

        return distance;
    }

    private void UseHint()
    {
        if (!roundStarted || roundPaused || inputLocked || hintsLeft <= 0)
        {
            return;
        }

        if (activeHint)
        {
            var repeatPath = FindPath(activeHintFirst.x, activeHintFirst.y, activeHintSecond.x, activeHintSecond.y);
            if (IsValidHintTarget(activeHintFirst, activeHintSecond) && repeatPath != null)
            {
                ClearSelection();
                tiles[activeHintFirst.x, activeHintFirst.y].Pulse();
                tiles[activeHintSecond.x, activeHintSecond.y].Pulse();
                ShowPath(repeatPath, true, 2.2f);
                PlayGameSound(hintClip);
                RecordPlayerEvent("重复提示", "重新显示已购买提示，不额外消耗次数");
                SetStatus("已重新显示上一条提示，不消耗次数。");
                UpdateStats();
                return;
            }

            activeHint = false;
        }

        var move = FindFirstPossibleMove();
        if (move == null)
        {
            RecordPlayerEvent("无解刷新", "玩家请求提示时棋盘无解，系统自动刷新");
            SetStatus("没有可消除组合，已自动刷新。");
            ShuffleRemainingTiles(false);
            return;
        }

        hintsLeft--;
        PlayGameSound(hintClip);
        activeHint = true;
        activeHintFirst = move.Value.First;
        activeHintSecond = move.Value.Second;
        ClearSelection();
        tiles[move.Value.First.x, move.Value.First.y].Pulse();
        tiles[move.Value.Second.x, move.Value.Second.y].Pulse();
        ShowPath(move.Value.Path, true, 2.2f);
        RecordPlayerEvent("使用提示", "提示 (" + move.Value.First.x + "," + move.Value.First.y + ") 到 (" + move.Value.Second.x + "," + move.Value.Second.y + ")");
        SetStatus("提示已显示，虚线指向一组可消除方块。");
        UpdateStats();
    }

    private void UseShuffle()
    {
        if (!roundStarted || roundPaused || inputLocked || shufflesLeft <= 0)
        {
            return;
        }

        shufflesLeft--;
        PlayGameSound(shuffleClip);
        RecordPlayerEvent("使用刷新", "玩家主动刷新剩余棋盘");
        ShuffleRemainingTiles(true);
    }

    private void ShuffleRemainingTiles(bool playerUsed)
    {
        activeHint = false;
        ClearSelection();
        ClearPath();

        var remaining = new List<int>();
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                if (board[row, column] >= 0)
                {
                    remaining.Add(board[row, column]);
                }
            }
        }

        if (remaining.Count == 0)
        {
            return;
        }

        for (var attempt = 0; attempt < 80; attempt++)
        {
            ShuffleList(remaining);
            var index = 0;
            for (var row = 1; row <= rows; row++)
            {
                for (var column = 1; column <= columns; column++)
                {
                    if (board[row, column] >= 0)
                    {
                        board[row, column] = remaining[index++];
                    }
                }
            }

            if (FindFirstPossibleMove() != null)
            {
                RefreshTileViews();
                RecordPlayerBoardState();
                SetStatus(playerUsed ? "棋盘已刷新。" : "无解棋盘已自动刷新。");
                UpdateStats();
                return;
            }
        }

        RefreshTileViews();
        RecordPlayerBoardState();
        SetStatus("棋盘已刷新，但可能仍然很难，必要时再用提示。");
        UpdateStats();
    }

    private bool IsValidHintTarget(Vector2Int first, Vector2Int second)
    {
        if (first.x < 1 || first.x > rows || first.y < 1 || first.y > columns ||
            second.x < 1 || second.x > rows || second.y < 1 || second.y > columns)
        {
            return false;
        }

        return board[first.x, first.y] >= 0 &&
            board[first.x, first.y] == board[second.x, second.y];
    }

    private void RecordPlayerBoardState()
    {
        if (initialBoardSnapshot != null)
        {
            playerBoardStates.Add(new BoardStateRecord(ElapsedGameTime(), CopyBoard(board)));
        }
    }

    private void EnsureSolvableBoard()
    {
        for (var attempt = 0; attempt < 80; attempt++)
        {
            if (FindFirstPossibleMove() != null)
            {
                return;
            }

            ShuffleRemainingTiles(false);
        }
    }

    private void RefreshTileViews()
    {
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                if (board[row, column] >= 0)
                {
                    tiles[row, column].SetValue(board[row, column], tileColors[board[row, column] % tileColors.Length]);
                }
                else
                {
                    tiles[row, column].Clear();
                }
            }
        }
    }

    private void RestoreBoardFromSnapshot()
    {
        if (initialBoardSnapshot == null)
        {
            return;
        }

        board = CopyBoard(initialBoardSnapshot);
        selectedTile = null;
        ClearPredictedTile();
        RefreshTileViews();
        ClearPath();
    }

    private void RestoreFinalPlayerBoard()
    {
        RestoreBoardFromSnapshot();
        for (var i = 0; i < playerMoves.Count; i++)
        {
            ApplyRecordRemoval(playerMoves[i]);
        }

        RefreshTileViews();
        ClearPath();
    }

    private MoveOption? FindFirstPossibleMove()
    {
        for (var firstRow = 1; firstRow <= rows; firstRow++)
        {
            for (var firstColumn = 1; firstColumn <= columns; firstColumn++)
            {
                if (board[firstRow, firstColumn] < 0)
                {
                    continue;
                }

                for (var secondRow = firstRow; secondRow <= rows; secondRow++)
                {
                    for (var secondColumn = 1; secondColumn <= columns; secondColumn++)
                    {
                        if (firstRow == secondRow && secondColumn <= firstColumn)
                        {
                            continue;
                        }

                        if (board[firstRow, firstColumn] != board[secondRow, secondColumn])
                        {
                            continue;
                        }

                        var path = FindPath(firstRow, firstColumn, secondRow, secondColumn);
                        if (path != null)
                        {
                            return new MoveOption(new Vector2Int(firstRow, firstColumn), new Vector2Int(secondRow, secondColumn), path);
                        }
                    }
                }
            }
        }

        return null;
    }

    private List<Vector2Int> FindPath(int startRow, int startColumn, int endRow, int endColumn)
    {
        if (startRow == endRow && startColumn == endColumn)
        {
            return null;
        }

        var points = new List<Vector2Int>
        {
            new Vector2Int(startRow, startColumn),
            new Vector2Int(endRow, endColumn),
        };
        if (IsClearSegment(points[0], points[1], endRow, endColumn))
        {
            return points;
        }

        for (var row = 0; row < rows + 2; row++)
        {
            for (var column = 0; column < columns + 2; column++)
            {
                var corner = new Vector2Int(row, column);
                if (!IsEmptyForPath(corner.x, corner.y, endRow, endColumn))
                {
                    continue;
                }

                points = new List<Vector2Int>
                {
                    new Vector2Int(startRow, startColumn),
                    corner,
                    new Vector2Int(endRow, endColumn),
                };

                if (IsClearSegment(points[0], points[1], endRow, endColumn) &&
                    IsClearSegment(points[1], points[2], endRow, endColumn))
                {
                    return SimplifyPath(points);
                }
            }
        }

        for (var firstRow = 0; firstRow < rows + 2; firstRow++)
        {
            for (var firstColumn = 0; firstColumn < columns + 2; firstColumn++)
            {
                var firstCorner = new Vector2Int(firstRow, firstColumn);
                if (!IsEmptyForPath(firstCorner.x, firstCorner.y, endRow, endColumn))
                {
                    continue;
                }

                if (!IsClearSegment(new Vector2Int(startRow, startColumn), firstCorner, endRow, endColumn))
                {
                    continue;
                }

                for (var secondRow = 0; secondRow < rows + 2; secondRow++)
                {
                    for (var secondColumn = 0; secondColumn < columns + 2; secondColumn++)
                    {
                        var secondCorner = new Vector2Int(secondRow, secondColumn);
                        if (!IsEmptyForPath(secondCorner.x, secondCorner.y, endRow, endColumn))
                        {
                            continue;
                        }

                        points = new List<Vector2Int>
                        {
                            new Vector2Int(startRow, startColumn),
                            firstCorner,
                            secondCorner,
                            new Vector2Int(endRow, endColumn),
                        };

                        if (IsClearSegment(points[1], points[2], endRow, endColumn) &&
                            IsClearSegment(points[2], points[3], endRow, endColumn))
                        {
                            return SimplifyPath(points);
                        }
                    }
                }
            }
        }

        return null;
    }

    private bool IsClearSegment(Vector2Int from, Vector2Int to, int endRow, int endColumn)
    {
        if (from.x != to.x && from.y != to.y)
        {
            return false;
        }

        var rowStep = from.x == to.x ? 0 : (to.x > from.x ? 1 : -1);
        var columnStep = from.y == to.y ? 0 : (to.y > from.y ? 1 : -1);
        var row = from.x + rowStep;
        var column = from.y + columnStep;

        while (row != to.x || column != to.y)
        {
            if (!IsEmptyForPath(row, column, endRow, endColumn))
            {
                return false;
            }

            row += rowStep;
            column += columnStep;
        }

        return true;
    }

    private bool IsEmptyForPath(int row, int column, int endRow, int endColumn)
    {
        if (row < 0 || row >= rows + 2 || column < 0 || column >= columns + 2)
        {
            return false;
        }

        return board[row, column] < 0;
    }

    private List<Vector2Int> SimplifyPath(List<Vector2Int> path)
    {
        for (var i = path.Count - 2; i > 0; i--)
        {
            var previous = path[i - 1];
            var current = path[i];
            var next = path[i + 1];
            if ((previous.x == current.x && current.x == next.x) ||
                (previous.y == current.y && current.y == next.y))
            {
                path.RemoveAt(i);
            }
        }

        return path;
    }

    private void ShowPath(List<Vector2Int> path, bool dashed, float duration)
    {
        ClearPath();
        pathVersion++;
        var shownVersion = pathVersion;
        for (var i = 1; i < path.Count; i++)
        {
            DrawSegment(GetBoardPoint(path[i - 1]), GetBoardPoint(path[i]), dashed);
        }

        if (duration > 0f)
        {
            StartCoroutine(ClearPathAfter(duration, shownVersion));
        }
    }

    private void DrawSegment(Vector2 from, Vector2 to, bool dashed)
    {
        var distance = Vector2.Distance(from, to);
        if (distance <= 0.1f)
        {
            return;
        }

        if (!dashed)
        {
            CreateLine(from, to, 5f, Color.white);
            return;
        }

        var direction = (to - from).normalized;
        var dash = 18f;
        var gap = 10f;
        for (var start = 0f; start < distance; start += dash + gap)
        {
            var end = Mathf.Min(start + dash, distance);
            CreateLine(from + direction * start, from + direction * end, 4f, new Color(1f, 1f, 1f, 0.86f));
        }
    }

    private void CreateLine(Vector2 from, Vector2 to, float thickness, Color color)
    {
        var line = new GameObject("Path Segment", typeof(RectTransform), typeof(Image));
        line.transform.SetParent(pathLayer, false);
        var rect = line.GetComponent<RectTransform>();
        var image = line.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        var middle = (from + to) * 0.5f;
        rect.anchoredPosition = middle;
        rect.sizeDelta = new Vector2(Vector2.Distance(from, to), thickness);
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg);
    }

    private Vector2 GetBoardPoint(Vector2Int boardPosition)
    {
        var x = -boardRect.sizeDelta.x * 0.5f + currentBoardPadding + currentCellSize * 0.5f + (boardPosition.y - 1) * (currentCellSize + currentCellSpacing);
        var y = boardRect.sizeDelta.y * 0.5f - currentBoardPadding - currentCellSize * 0.5f - (boardPosition.x - 1) * (currentCellSize + currentCellSpacing);
        return new Vector2(x, y);
    }

    private IEnumerator ClearPathAfter(float seconds, int shownVersion)
    {
        yield return new WaitForSeconds(seconds);
        if (pathVersion == shownVersion)
        {
            ClearPath();
        }
    }

    private void ClearPath()
    {
        pathVersion++;
        if (pathLayer == null)
        {
            return;
        }

        for (var i = pathLayer.childCount - 1; i >= 0; i--)
        {
            Destroy(pathLayer.GetChild(i).gameObject);
        }
    }

    private IEnumerator PlayShatter(TileView tile)
    {
        var center = GetBoardPoint(new Vector2Int(tile.Row, tile.Column));
        var baseColor = tile.LastColor;
        for (var i = 0; i < 8; i++)
        {
            var shard = new GameObject("Shard", typeof(RectTransform), typeof(Image));
            shard.transform.SetParent(pathLayer, false);
            var rect = shard.GetComponent<RectTransform>();
            var image = shard.GetComponent<Image>();
            image.color = baseColor;
            image.raycastTarget = false;
            rect.anchoredPosition = center + Random.insideUnitCircle * 10f;
            rect.sizeDelta = new Vector2(Random.Range(10f, 18f), Random.Range(10f, 18f));
            rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            StartCoroutine(AnimateShard(rect, image, Random.insideUnitCircle.normalized * Random.Range(28f, 70f)));
        }

        yield return null;
    }

    private IEnumerator AnimateShard(RectTransform rect, Image image, Vector2 drift)
    {
        var start = rect.anchoredPosition;
        var color = image.color;
        for (var t = 0f; t < 1f; t += Time.deltaTime / 0.34f)
        {
            rect.anchoredPosition = start + drift * t;
            rect.localScale = Vector3.one * Mathf.Lerp(1f, 0.2f, t);
            color.a = Mathf.Lerp(1f, 0f, t);
            image.color = color;
            yield return null;
        }

        Destroy(rect.gameObject);
    }

    private bool IsCleared()
    {
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                if (board[row, column] >= 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void ClearSelection()
    {
        if (selectedTile != null)
        {
            selectedTile.SetSelected(false);
            selectedTile = null;
        }
    }

    private void ResolveHintIfMatched(TileView first, TileView second)
    {
        if (!activeHint)
        {
            return;
        }

        var firstPosition = new Vector2Int(first.Row, first.Column);
        var secondPosition = new Vector2Int(second.Row, second.Column);
        var sameOrder = firstPosition == activeHintFirst && secondPosition == activeHintSecond;
        var reverseOrder = firstPosition == activeHintSecond && secondPosition == activeHintFirst;
        if (sameOrder || reverseOrder)
        {
            activeHint = false;
        }
    }

    private void UpdateStats()
    {
        movesText.text = "步数：" + moves;
        matchText.text = "消除：" + matches + "/" + rows * columns / 2;
        scoreText.text = "积分：" + score;
        helpText.text = "提示：" + hintsLeft + "  刷新：" + shufflesLeft;
        hintButton.interactable = !replayActive && roundStarted && !roundPaused && hintsLeft > 0 && !inputLocked && !autoSolveRunning;
        shuffleButton.interactable = !replayActive && roundStarted && !roundPaused && shufflesLeft > 0 && !inputLocked && !autoSolveRunning;
        startButton.interactable = !replayActive && !roundStarted;
        pauseButton.interactable = !replayActive && roundStarted && playerFinishTime <= 0f;
        autoSolveButton.interactable = !replayActive && playerFinishTime <= 0f && !resultsShown && !autoSolveRunning;
        replayButton.interactable = !Application.isMobilePlatform && (resultsShown || playerFinishTime > 0f || replayActive || watchActive);
        settingsButton.interactable = !replayActive;
        startButtonLabel.text = roundStarted ? "已开始" : "开始";
        pauseButtonLabel.text = roundPaused ? "继续" : "暂停";
        var replayLabel = GetReplayButtonLabel();
        SetButtonLabel(replayButton, replayLabel);
        UpdateCompetitorText();
    }

    private string GetReplayButtonLabel()
    {
        if (replayActive)
        {
            return replayPlaying ? "暂停复盘" : "播放复盘";
        }

        if (watchActive || ShouldOfferWatch())
        {
            return "观战";
        }

        return "复盘";
    }

    private bool ShouldOfferWatch()
    {
        return playerFinishTime > 0f && competitors.Count > 0 && !AllCompetitorsFinished();
    }

    private void SetLeaderboardMode(int mode)
    {
        leaderboardMode = Mathf.Clamp(mode, 0, 3);
        if (resultsShown)
        {
            ShowFinalResults(true);
        }
        else
        {
            UpdateCompetitorText();
        }
    }

    private void ToggleSettingsPanel()
    {
        if (settingsPanel == null)
        {
            return;
        }

        if (settingsPanel.activeSelf)
        {
            CloseSettingsPanel();
            return;
        }

        OpenSettingsPanel();
    }

    private void OpenSettingsPanel()
    {
        if (roundStarted && playerFinishTime <= 0f && !roundPaused)
        {
            settingsPausedRound = true;
            roundPaused = true;
            pausedStartedAt = Time.time;
            inputLocked = true;
            RecordPlayerEvent("暂停", "打开设置，比赛自动暂停");
        }
        else
        {
            settingsPausedRound = false;
        }

        settingsPanel.SetActive(true);
        settingsPanel.transform.SetAsLastSibling();
        PlayUiSound(panelOpenClip);
        UpdateSettingsSummary();
        UpdateStats();
    }

    private void ShowHotkeyPanel()
    {
        if (hotkeyPanel == null)
        {
            return;
        }

        CreateHotkeyMenuButtons();
        hotkeyPanel.SetActive(true);
        hotkeyPanel.transform.SetAsLastSibling();
    }

    private void CloseHotkeyPanel()
    {
        if (hotkeyPanel != null)
        {
            hotkeyPanel.SetActive(false);
        }
    }

    private void CloseHotkeyOneLevel()
    {
        if (hotkeyPanel == null || !hotkeyPanel.activeSelf)
        {
            return;
        }

        if (hotkeyCustomOpen)
        {
            CreateHotkeyMenuButtons();
            return;
        }

        CloseHotkeyPanel();
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            settingsPanel.transform.SetAsLastSibling();
        }
    }

    private void CreateHotkeyMenuButtons()
    {
        hotkeyCustomOpen = false;
        if (hotkeyStatusText != null)
        {
            hotkeyStatusText.text = "可批量启用/关闭，也可进入自定义方案。";
        }

        ClearHotkeyButtons();
        CreateButton("Hotkey All Off", hotkeyCustomContent, "全部关闭", new Color(0.48f, 0.22f, 0.22f)).onClick.AddListener(() => SetAllHotkeys(false));
        CreateButton("Hotkey All On", hotkeyCustomContent, "全部开启", new Color(0.22f, 0.44f, 0.28f)).onClick.AddListener(() => SetAllHotkeys(true));
        CreateButton("Hotkey Custom", hotkeyCustomContent, "自定义方案", new Color(0.24f, 0.38f, 0.56f)).onClick.AddListener(CreateHotkeyCustomButtons);
        CreateButton("Hotkey Middle Mouse", hotkeyCustomContent, GetMiddleMouseHotkeyLabel(), new Color(0.30f, 0.42f, 0.56f)).onClick.AddListener(() =>
        {
            CycleMiddleMouseHotkey();
            CreateHotkeyMenuButtons();
        });
        CreateButton("Hotkey Back", hotkeyCustomContent, "返回", new Color(0.38f, 0.40f, 0.46f)).onClick.AddListener(CloseHotkeyOneLevel);
        FitHotkeyContent();
    }

    private void CreateHotkeyCustomButtons()
    {
        hotkeyCustomOpen = true;
        if (hotkeyStatusText != null)
        {
            hotkeyStatusText.text = "点击单项可开关；点击中键项可循环绑定常用功能。";
        }

        ClearHotkeyButtons();
        for (var i = 0; i < hotkeysEnabled.Length; i++)
        {
            var index = i;
            CreateButton("Hotkey Item " + i, hotkeyCustomContent, GetHotkeyLabel(i), new Color(0.24f, 0.38f, 0.56f)).onClick.AddListener(() =>
            {
                hotkeysEnabled[index] = !hotkeysEnabled[index];
                SaveSettings();
                CreateHotkeyCustomButtons();
            });
        }

        CreateButton("Hotkey Middle Mouse Custom", hotkeyCustomContent, GetMiddleMouseHotkeyLabel(), new Color(0.30f, 0.42f, 0.56f)).onClick.AddListener(() =>
        {
            CycleMiddleMouseHotkey();
            CreateHotkeyCustomButtons();
            if (hotkeyStatusText != null)
            {
                hotkeyStatusText.text = "中键快捷键已设为：" + GetHotkeyActionName(middleMouseHotkeyAction);
            }
        });
        CreateButton("Hotkey Custom Back", hotkeyCustomContent, "返回", new Color(0.38f, 0.40f, 0.46f)).onClick.AddListener(CreateHotkeyMenuButtons);
        FitHotkeyContent();
    }

    private void ClearHotkeyButtons()
    {
        if (hotkeyCustomContent == null)
        {
            return;
        }

        for (var i = hotkeyCustomContent.childCount - 1; i >= 0; i--)
        {
            Destroy(hotkeyCustomContent.GetChild(i).gameObject);
        }
    }

    private void SetAllHotkeys(bool enabled)
    {
        for (var i = 0; i < hotkeysEnabled.Length; i++)
        {
            hotkeysEnabled[i] = enabled;
        }

        SaveSettings();
        CreateHotkeyMenuButtons();
        if (hotkeyStatusText != null)
        {
            hotkeyStatusText.text = enabled ? "已成功开启所有快捷键。" : "已成功关闭所有快捷键。";
        }

        if (hotkeyPanel != null)
        {
            hotkeyPanel.transform.SetAsLastSibling();
        }

        SetStatus(enabled ? "已开启全部快捷键。" : "已关闭全部快捷键。");
    }

    private void FitHotkeyContent()
    {
        if (hotkeyCustomContent == null)
        {
            return;
        }

        var grid = hotkeyCustomContent.GetComponent<GridLayoutGroup>();
        var columns = Mathf.Max(1, grid.constraintCount);
        var rowsCount = Mathf.CeilToInt(hotkeyCustomContent.childCount / (float)columns);
        var height = rowsCount * grid.cellSize.y + Mathf.Max(0, rowsCount - 1) * grid.spacing.y + grid.padding.vertical;
        hotkeyCustomContent.sizeDelta = new Vector2(0, Mathf.Max(360f, height));
    }

    private string GetHotkeyLabel(int index)
    {
        var state = hotkeysEnabled[index] ? "开" : "关";
        switch (index)
        {
            case 0: return "返回：ESC/右键/" + state;
            case 1: return "开始暂停：Q/" + state;
            case 2: return "提示：W/" + state;
            case 3: return "刷新：E/" + state;
            case 4: return "代打：A/" + state;
            case 5: return "复盘观战：S/" + state;
            case 6: return "设置：D/" + state;
            case 7: return "回放暂停：P/" + state;
            case 8: return "重开当前：F5/" + state;
            case 9: return "简单重开：Z/" + state;
            case 10: return "普通重开：X/" + state;
            case 11: return "困难重开：C/" + state;
            case 12: return "对象切换：1-4/" + state;
            default: return "快捷键/" + state;
        }
    }

    private string GetMiddleMouseHotkeyLabel()
    {
        return "中键：" + GetHotkeyActionName(middleMouseHotkeyAction);
    }

    private string GetHotkeyActionName(int index)
    {
        switch (index)
        {
            case 1: return "开始/暂停";
            case 2: return "提示";
            case 3: return "刷新";
            case 4: return "代打";
            case 5: return "复盘/观战";
            case 6: return "设置";
            case 7: return "播放/暂停";
            case 8: return "重开当前";
            case 9: return "简单重开";
            case 10: return "普通重开";
            case 11: return "困难重开";
            default: return "关闭";
        }
    }

    private void CycleMiddleMouseHotkey()
    {
        middleMouseHotkeyAction++;
        if (middleMouseHotkeyAction > 11)
        {
            middleMouseHotkeyAction = 0;
        }

        SaveSettings();
        if (hotkeyStatusText != null)
        {
            hotkeyStatusText.text = "中键快捷键已设为：" + GetHotkeyActionName(middleMouseHotkeyAction);
        }

        if (hotkeyPanel != null)
        {
            hotkeyPanel.transform.SetAsLastSibling();
        }

        SetStatus("中键快捷键已设为：" + GetHotkeyActionName(middleMouseHotkeyAction));
    }

    private bool CloseTopPanel()
    {
        if (historyDeleteConfirmPanel != null && historyDeleteConfirmPanel.activeSelf)
        {
            historyDeleteConfirmPanel.SetActive(false);
            return true;
        }

        if (hotkeyPanel != null && hotkeyPanel.activeSelf)
        {
            CloseHotkeyOneLevel();
            return true;
        }

        if (historyPanel != null && historyPanel.activeSelf)
        {
            CloseHistoryPanel();
            return true;
        }

        if (exitConfirmPanel != null && exitConfirmPanel.activeSelf)
        {
            exitConfirmPanel.SetActive(false);
            return true;
        }

        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            CloseSettingsPanel();
            return true;
        }

        if (watchActive)
        {
            ExitWatch();
            return true;
        }

        if (replayActive)
        {
            ExitReplay();
            return true;
        }

        return false;
    }

    private bool CloseTopPopupPanel()
    {
        if (historyDeleteConfirmPanel != null && historyDeleteConfirmPanel.activeSelf)
        {
            historyDeleteConfirmPanel.SetActive(false);
            return true;
        }

        if (hotkeyPanel != null && hotkeyPanel.activeSelf)
        {
            CloseHotkeyOneLevel();
            return true;
        }

        if (historyPanel != null && historyPanel.activeSelf)
        {
            CloseHistoryPanel();
            return true;
        }

        if (exitConfirmPanel != null && exitConfirmPanel.activeSelf)
        {
            exitConfirmPanel.SetActive(false);
            return true;
        }

        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            CloseSettingsPanel();
            return true;
        }

        return false;
    }

    private bool HotkeyOn(int index)
    {
        return index >= 0 && index < hotkeysEnabled.Length && hotkeysEnabled[index];
    }

    private void HandleHotkeys()
    {
        if (Application.isMobilePlatform)
        {
            return;
        }

        if (hotkeyPanel != null && hotkeyPanel.activeSelf)
        {
            return;
        }

        if ((settingsPanel != null && settingsPanel.activeSelf) ||
            (historyPanel != null && historyPanel.activeSelf) ||
            (exitConfirmPanel != null && exitConfirmPanel.activeSelf) ||
            (historyDeleteConfirmPanel != null && historyDeleteConfirmPanel.activeSelf))
        {
            return;
        }

        if (HotkeyOn(1) && Input.GetKeyDown(KeyCode.Q))
        {
            ExecuteHotkeyAction(1);
        }

        if (HotkeyOn(2) && Input.GetKeyDown(KeyCode.W))
        {
            ExecuteHotkeyAction(2);
        }

        if (HotkeyOn(3) && Input.GetKeyDown(KeyCode.E))
        {
            ExecuteHotkeyAction(3);
        }

        if (HotkeyOn(4) && Input.GetKeyDown(KeyCode.A))
        {
            ExecuteHotkeyAction(4);
        }

        if (HotkeyOn(5) && Input.GetKeyDown(KeyCode.S))
        {
            ExecuteHotkeyAction(5);
        }

        if (HotkeyOn(6) && Input.GetKeyDown(KeyCode.D))
        {
            ExecuteHotkeyAction(6);
        }

        if (HotkeyOn(7) && Input.GetKeyDown(KeyCode.P))
        {
            ExecuteHotkeyAction(7);
        }

        if (HotkeyOn(8) && Input.GetKeyDown(KeyCode.F5))
        {
            ExecuteHotkeyAction(8);
        }

        if (HotkeyOn(9) && Input.GetKeyDown(KeyCode.Z))
        {
            ExecuteHotkeyAction(9);
        }

        if (HotkeyOn(10) && Input.GetKeyDown(KeyCode.X))
        {
            ExecuteHotkeyAction(10);
        }

        if (HotkeyOn(11) && Input.GetKeyDown(KeyCode.C))
        {
            ExecuteHotkeyAction(11);
        }

        if (Input.GetMouseButtonDown(2) && middleMouseHotkeyAction > 0 && HotkeyOn(middleMouseHotkeyAction))
        {
            ExecuteHotkeyAction(middleMouseHotkeyAction);
        }

        if (HotkeyOn(12))
        {
            HandleSubjectNumberHotkeys();
        }
    }

    private void HandleSubjectNumberHotkeys()
    {
        if (!replayActive && !watchActive && !replaySelectorOpen && !watchSelectorOpen)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) ToggleReplaySubjectByIndex(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ToggleReplaySubjectByIndex(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ToggleReplaySubjectByIndex(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) ToggleReplaySubjectByIndex(3);
    }

    private void ExecuteHotkeyAction(int index)
    {
        switch (index)
        {
            case 1:
                if (!roundStarted) StartRound(); else TogglePauseRound();
                break;
            case 2:
                UseHint();
                break;
            case 3:
                UseShuffle();
                break;
            case 4:
                StartAutoSolve();
                break;
            case 5:
                ToggleReplayToolbar();
                break;
            case 6:
                ToggleSettingsPanel();
                break;
            case 7:
                ToggleReplayPlayback();
                break;
            case 8:
                RestartCurrentGame();
                break;
            case 9:
                RestartGame(6, 8, 12);
                break;
            case 10:
                RestartGame(7, 10, 18);
                break;
            case 11:
                RestartGame(8, 12, 36);
                break;
        }
    }

    private void ToggleReplaySubjectByIndex(int index)
    {
        var subjects = new List<string>();
        if (!watchActive && !watchSelectorOpen)
        {
            subjects.Add("玩家");
        }

        for (var i = 0; i < competitors.Count; i++)
        {
            if (!watchActive && !watchSelectorOpen || !competitors[i].Finished)
            {
                subjects.Add(competitors[i].Config.Name);
            }
        }

        if (index < 0 || index >= subjects.Count)
        {
            return;
        }

        ToggleReplaySubject(subjects[index]);
    }

    private void CloseSettingsPanel()
    {
        SaveSettings();
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        PlayUiSound(panelCloseClip);

        if (settingsPausedRound && roundStarted && playerFinishTime <= 0f)
        {
            if (pausedStartedAt > 0f)
            {
                pausedTimeTotal += Time.time - pausedStartedAt;
            }

            pausedStartedAt = 0f;
            roundPaused = false;
            inputLocked = pairRemovalRunning || autoSolveRunning;
            RecordPlayerEvent("思考中", "关闭设置，比赛继续");
            UpdateStats();
        }

        settingsPausedRound = false;
    }

    private void ShowExitConfirmation()
    {
        if (exitConfirmPanel != null)
        {
            exitConfirmPanel.SetActive(true);
            exitConfirmPanel.transform.SetAsLastSibling();
            PlayUiSound(panelOpenClip);
        }
    }

    private void CloseHistoryPanel()
    {
        selectedHistoryRows.Clear();
        if (historyDeleteConfirmPanel != null)
        {
            historyDeleteConfirmPanel.SetActive(false);
        }

        if (historyPanel != null)
        {
            historyPanel.SetActive(false);
        }
        PlayUiSound(panelCloseClip);
    }

    private void ToggleFullScreenMode()
    {
        if (Application.isMobilePlatform)
        {
            SetStatus("手机端固定横屏全屏运行，不使用窗口切换。");
            return;
        }

        Screen.fullScreen = !Screen.fullScreen;
        Screen.fullScreenMode = Screen.fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        SaveSettings();
        UpdateSettingsSummary();
    }

    private void ApplyFrameRate(int targetFrameRate)
    {
        highFrameQualityMode = false;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFrameRate;
        SaveSettings();
        UpdateSettingsSummary();
    }

    private void ApplyVSync(bool enabled)
    {
        if (Application.isMobilePlatform)
        {
            SetStatus("手机端不使用垂直同步开关，请使用帧率档位。");
            return;
        }

        highFrameQualityMode = false;
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        if (enabled)
        {
            Application.targetFrameRate = -1;
        }

        SaveSettings();
        UpdateSettingsSummary();
    }

    private void ApplyResolution(int width, int height)
    {
        highFrameQualityMode = false;
        ApplyResolutionInternal(width, height);
        SaveSettings();
        UpdateSettingsSummary();
    }

    private void ApplyResolutionInternal(int width, int height)
    {
        selectedResolutionWidth = width;
        selectedResolutionHeight = height;
        if (!Application.isMobilePlatform)
        {
            Screen.SetResolution(width, height, Screen.fullScreen);
            return;
        }

        SetStatus("手机端使用设备原生横屏分辨率，已保存偏好但不强制改系统分辨率。");
    }

    private bool AreAllAiOpponentsEnabled()
    {
        return noviceAiEnabled && skilledAiEnabled && masterAiEnabled;
    }

    private void ToggleAllAiOpponents()
    {
        var enableAll = !AreAllAiOpponentsEnabled();
        noviceAiEnabled = enableAll;
        skilledAiEnabled = enableAll;
        masterAiEnabled = enableAll;

        UpdateSettingsSummary();
        SaveSettings();
        PlayUiSound(toggleClip);
        SetStatus(enableAll ? "已开启全部 AI，高手 AI 保持当前特长设置。" : "已关闭全部 AI，对战将变为个人局。");
    }

    private void ToggleFrameQualityMode()
    {
        highFrameQualityMode = !highFrameQualityMode;
        if (highFrameQualityMode)
        {
            ApplyHighFrameQualityPreset();
            SetStatus("已切换为高帧高画：最高画质，无上限帧率。");
        }
        else
        {
            ApplyBalancedFrameQualityPreset();
            SetStatus("已切换为均衡帧画：1920x1080，60 FPS。");
        }

        UpdateSettingsSummary();
        SaveSettings();
        PlayUiSound(toggleClip);
    }

    private void ToggleSoundEnabled()
    {
        soundEnabled = !soundEnabled;
        ApplySoundVolume();
        UpdateSettingsSummary();
        SaveSettings();
        if (soundEnabled)
        {
            PlayUiSound(toggleClip);
        }

        SetStatus(soundEnabled ? "音效已开启。" : "音效已关闭。");
    }

    private void CycleSoundVolume()
    {
        soundVolumePercent += 20;
        if (soundVolumePercent > 100)
        {
            soundVolumePercent = 0;
        }

        ApplySoundVolume();
        UpdateSettingsSummary();
        SaveSettings();
        if (soundEnabled && soundVolumePercent > 0)
        {
            PlayUiSound(confirmClip);
        }

        SetStatus(soundEnabled ? "音效音量已调整为 " + soundVolumePercent + "%。" : "音效已关闭，音量设置会在开启后生效。");
    }

    private void TestSoundEffects()
    {
        if (!soundEnabled)
        {
            SetStatus("音效已关闭，开启后才能试听。");
            return;
        }

        if (soundVolumePercent <= 0)
        {
            SetStatus("音效音量为 0%，调高后才能试听。");
            return;
        }

        PlayUiSound(confirmClip);
        SetStatus("已播放试听音效。");
    }

    private void ApplyHighFrameQualityPreset()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        var best = GetBestDesktopResolution();
        var bestWidth = best.x;
        var bestHeight = best.y;
        ApplyResolutionInternal(bestWidth, bestHeight);
        if (QualitySettings.names != null && QualitySettings.names.Length > 0)
        {
            QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1, true);
        }
    }

    private Vector2Int GetBestDesktopResolution()
    {
        var bestWidth = Mathf.Max(Screen.width, Screen.currentResolution.width);
        var bestHeight = Mathf.Max(Screen.height, Screen.currentResolution.height);
        foreach (var resolution in Screen.resolutions)
        {
            if (resolution.width * resolution.height > bestWidth * bestHeight)
            {
                bestWidth = resolution.width;
                bestHeight = resolution.height;
            }
        }

        if (!Application.isMobilePlatform && bestWidth <= 1920 && bestHeight <= 1080)
        {
            bestWidth = 3840;
            bestHeight = 2160;
        }

        return new Vector2Int(Mathf.Max(1280, bestWidth), Mathf.Max(720, bestHeight));
    }

    private void ApplyBalancedFrameQualityPreset()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        ApplyResolutionInternal(1920, 1080);
    }

    private void ToggleAiOpponent(int index)
    {
        if (index == 0)
        {
            noviceAiEnabled = !noviceAiEnabled;
        }
        else if (index == 1)
        {
            skilledAiEnabled = !skilledAiEnabled;
        }
        else if (index == 2)
        {
            masterAiEnabled = !masterAiEnabled;
        }

        UpdateSettingsSummary();
        SaveSettings();
        SetStatus("AI 对手选择已更新，下一局生效。");
    }

    private void ToggleMasterTrait(int index)
    {
        if (index == 0)
        {
            masterSpeedMode = !masterSpeedMode;
        }
        else
        {
            masterScoreMode = !masterScoreMode;
        }

        UpdateSettingsSummary();
        SaveSettings();
        SetStatus("高手 AI 特长已更新，下一局生效。");
    }

    private void ToggleWaitForSlowAi()
    {
        waitForSlowAi = !waitForSlowAi;
        UpdateSettingsSummary();
        SaveSettings();
        SetStatus(waitForSlowAi ? "玩家完成后会等待 AI 自然结束。" : "玩家完成后会快速结算未完成 AI。");
    }

    private void ToggleOnlyRecordValidHistory()
    {
        onlyRecordValidHistory = !onlyRecordValidHistory;
        UpdateSettingsSummary();
        SaveSettings();
        SetStatus(onlyRecordValidHistory ? "历史记录仅保存有效对局。" : "历史记录会保存代打和快速结算局，便于测试。");
    }

    private void RequestToggleScoreAdjustment()
    {
        pendingClearAllHistory = false;
        pendingClearEveryHistory = false;
        pendingScoreAdjustmentToggle = true;
        ShowHistoryConfirm("确认切换", useScoreAdjustment ?
            "关闭后：综合榜更接近原始积分和速度，不再进行时间补偿/惩罚。确定关闭吗？" :
            "开启后：系统会提倡更快操作和更优路径，对异常慢高分或快低分进行补偿/惩罚。确定开启吗？");
    }

    private void ToggleScoreAdjustment()
    {
        useScoreAdjustment = !useScoreAdjustment;
        UpdateSettingsSummary();
        SaveSettings();
        SetStatus(useScoreAdjustment ? "综合榜已启用补偿与惩罚：速度与积分会互相校正。" : "综合榜已关闭补偿与惩罚：更接近原始积分和速度。");
    }

    private bool IsAiOpponentEnabled(int index)
    {
        if (index == 0)
        {
            return noviceAiEnabled;
        }

        if (index == 1)
        {
            return skilledAiEnabled;
        }

        return masterAiEnabled;
    }

    private void ApplyAiPanelVisible(bool visible)
    {
        showAiPanelInGame = visible;
        if (sidePanelObject != null)
        {
            sidePanelObject.SetActive(showAiPanelInGame || playerFinishTime > 0f || replayActive);
        }

        if (boardRect != null)
        {
            boardRect.anchoredPosition = showAiPanelInGame ? new Vector2(-135, -122) : new Vector2(0, -122);
        }

        ApplyResponsiveLayout();
        UpdateSettingsSummary();
        SaveSettings();
    }

    private void LoadSettings()
    {
        noviceAiEnabled = PlayerPrefs.GetInt("llk_ai_novice", 1) == 1;
        skilledAiEnabled = PlayerPrefs.GetInt("llk_ai_skilled", 1) == 1;
        masterAiEnabled = PlayerPrefs.GetInt("llk_ai_master", 1) == 1;
        masterSpeedMode = PlayerPrefs.GetInt("llk_master_speed", 1) == 1;
        masterScoreMode = PlayerPrefs.GetInt("llk_master_score", 0) == 1;
        waitForSlowAi = PlayerPrefs.GetInt("llk_wait_slow_ai", 0) == 1;
        showAiPanelInGame = PlayerPrefs.GetInt("llk_show_ai_panel", 1) == 1;
        onlyRecordValidHistory = PlayerPrefs.GetInt("llk_history_valid_only", 1) == 1;
        useScoreAdjustment = PlayerPrefs.GetInt("llk_score_adjustment", 0) == 1;
        highFrameQualityMode = PlayerPrefs.GetInt("llk_frame_quality_high", 0) == 1;
        soundEnabled = PlayerPrefs.GetInt("llk_sound_enabled", 1) == 1;
        soundVolumePercent = Mathf.Clamp(Mathf.RoundToInt(PlayerPrefs.GetInt("llk_sound_volume", 60) / 20f) * 20, 0, 100);
        middleMouseHotkeyAction = Mathf.Clamp(PlayerPrefs.GetInt("llk_middle_mouse_hotkey", 2), 0, 11);
        for (var i = 0; i < hotkeysEnabled.Length; i++)
        {
            hotkeysEnabled[i] = PlayerPrefs.GetInt("llk_hotkey_" + i, 1) == 1;
        }

        selectedResolutionWidth = PlayerPrefs.GetInt("llk_resolution_width", Screen.width);
        selectedResolutionHeight = PlayerPrefs.GetInt("llk_resolution_height", Screen.height);
    }

    private void ApplyLoadedDisplaySettings()
    {
        QualitySettings.vSyncCount = PlayerPrefs.GetInt("llk_vsync", 0);
        Application.targetFrameRate = PlayerPrefs.GetInt("llk_target_fps", 120);
        if (highFrameQualityMode)
        {
            ApplyHighFrameQualityPreset();
        }

        var fullScreen = PlayerPrefs.GetInt("llk_fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        if (Application.isMobilePlatform)
        {
            ConfigureMobileRuntime();
            return;
        }

        Screen.fullScreenMode = fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(selectedResolutionWidth, selectedResolutionHeight, fullScreen);
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetInt("llk_ai_novice", noviceAiEnabled ? 1 : 0);
        PlayerPrefs.SetInt("llk_ai_skilled", skilledAiEnabled ? 1 : 0);
        PlayerPrefs.SetInt("llk_ai_master", masterAiEnabled ? 1 : 0);
        PlayerPrefs.SetInt("llk_master_speed", masterSpeedMode ? 1 : 0);
        PlayerPrefs.SetInt("llk_master_score", masterScoreMode ? 1 : 0);
        PlayerPrefs.SetInt("llk_wait_slow_ai", waitForSlowAi ? 1 : 0);
        PlayerPrefs.SetInt("llk_show_ai_panel", showAiPanelInGame ? 1 : 0);
        PlayerPrefs.SetInt("llk_history_valid_only", onlyRecordValidHistory ? 1 : 0);
        PlayerPrefs.SetInt("llk_score_adjustment", useScoreAdjustment ? 1 : 0);
        PlayerPrefs.SetInt("llk_frame_quality_high", highFrameQualityMode ? 1 : 0);
        PlayerPrefs.SetInt("llk_sound_enabled", soundEnabled ? 1 : 0);
        PlayerPrefs.SetInt("llk_sound_volume", soundVolumePercent);
        PlayerPrefs.SetInt("llk_middle_mouse_hotkey", middleMouseHotkeyAction);
        for (var i = 0; i < hotkeysEnabled.Length; i++)
        {
            PlayerPrefs.SetInt("llk_hotkey_" + i, hotkeysEnabled[i] ? 1 : 0);
        }

        PlayerPrefs.SetInt("llk_vsync", QualitySettings.vSyncCount);
        PlayerPrefs.SetInt("llk_target_fps", Application.targetFrameRate);
        PlayerPrefs.SetInt("llk_fullscreen", Screen.fullScreen ? 1 : 0);
        PlayerPrefs.SetInt("llk_resolution_width", selectedResolutionWidth > 0 ? selectedResolutionWidth : Screen.width);
        PlayerPrefs.SetInt("llk_resolution_height", selectedResolutionHeight > 0 ? selectedResolutionHeight : Screen.height);
        PlayerPrefs.Save();

        if (settingsSummaryText != null)
        {
            UpdateSettingsSummary();
            settingsSummaryText.text += " / 已保存";
        }
    }

    private void UpdateSettingsSummary()
    {
        if (settingsSummaryText == null)
        {
            return;
        }

        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            settingsPanel.transform.SetAsLastSibling();
        }

        if (historyPanel != null && historyPanel.activeSelf)
        {
            historyPanel.transform.SetAsLastSibling();
        }

        if (hotkeyPanel != null && hotkeyPanel.activeSelf)
        {
            hotkeyPanel.transform.SetAsLastSibling();
        }

        if (historyDeleteConfirmPanel != null && historyDeleteConfirmPanel.activeSelf)
        {
            historyDeleteConfirmPanel.transform.SetAsLastSibling();
        }

        var frameText = QualitySettings.vSyncCount > 0 ? "垂直同步" : (Application.targetFrameRate < 0 ? "无上限帧" : Application.targetFrameRate + " FPS");
        var resolutionText = (selectedResolutionWidth > 0 ? selectedResolutionWidth : Screen.width) + "x" + (selectedResolutionHeight > 0 ? selectedResolutionHeight : Screen.height);
        settingsSummaryText.text = "当前：" + resolutionText + " / " + (Screen.fullScreen ? "全屏" : "窗口") + " / " + frameText + " / " + GetAiSelectionLabel() + " / 高手:" + GetMasterTraitLabel() + " / " + (waitForSlowAi ? "观战等待" : "快速结算") + " / " + (showAiPanelInGame ? "显示AI" : "沉浸模式") + " / " + (onlyRecordValidHistory ? "仅有效历史" : "记录测试局") + " / " + (useScoreAdjustment ? "综合:补偿惩罚" : "综合:原始") + " / " + (highFrameQualityMode ? "极致" : "均衡") + " / 音效:" + (soundEnabled ? "开 " + soundVolumePercent + "%" : "关");
        RefreshMiscButtonLabels();
    }

    private void RefreshMiscButtonLabels()
    {
        SetButtonLabel(allAiToggleButton, AreAllAiOpponentsEnabled() ? "全部AI：开" : "全部AI：关");
        SetButtonLabel(frameQualityToggleButton, highFrameQualityMode ? "帧画：极致" : "帧画：均衡");
        SetButtonLabel(soundToggleButton, soundEnabled ? "音效：开" : "音效：关");
        SetButtonLabel(soundVolumeButton, "音量：" + soundVolumePercent + "%");
    }

    private string GetAiSelectionLabel()
    {
        var names = new List<string>();
        if (noviceAiEnabled)
        {
            names.Add("新手");
        }

        if (skilledAiEnabled)
        {
            names.Add("熟练");
        }

        if (masterAiEnabled)
        {
            names.Add("高手");
        }

        return names.Count == 0 ? "无AI" : "AI:" + string.Join(",", names);
    }

    private string GetMasterTraitLabel()
    {
        if (masterSpeedMode && masterScoreMode)
        {
            return "全能";
        }

        if (masterSpeedMode)
        {
            return "速度";
        }

        if (masterScoreMode)
        {
            return "积分";
        }

        return "陪练";
    }

    private void UpdatePredictedTile()
    {
        if (tiles == null || !roundStarted || roundPaused || inputLocked || (settingsPanel != null && settingsPanel.activeSelf))
        {
            ClearPredictedTile();
            return;
        }

        var mouseDelta = (Vector2)Input.mousePosition - lastMousePosition;
        if (mouseDelta.sqrMagnitude < 4f)
        {
            ClearPredictedTile();
            return;
        }

        var nextPredicted = GetTileFromScreenPoint((Vector2)Input.mousePosition + mouseDelta.normalized * (currentCellSize * 0.72f));
        if (nextPredicted == null)
        {
            ClearPredictedTile();
            return;
        }

        if (predictedTile == nextPredicted)
        {
            return;
        }

        ClearPredictedTile();
        predictedTile = nextPredicted;
        predictedTile.SetPredicted(true);
    }

    private void ClearPredictedTile()
    {
        if (predictedTile != null)
        {
            predictedTile.SetPredicted(false);
            predictedTile = null;
        }
    }

    private void UpdateTouchInput()
    {
        if (Input.touchCount > 1)
        {
            ClearPredictedTile();
            var handled = 0;
            for (var i = 0; i < Input.touchCount && handled < 4; i++)
            {
                var multiTouch = Input.GetTouch(i);
                if (multiTouch.phase != TouchPhase.Ended)
                {
                    continue;
                }

                var tile = GetTileFromScreenPoint(multiTouch.position);
                if (tile != null)
                {
                    SelectTile(tile);
                    handled++;
                }
            }

            return;
        }

        var touch = Input.GetTouch(0);
        if (touch.phase == TouchPhase.Began)
        {
            lastTouchPosition = touch.position;
            UpdatePredictedTileFromScreenPoint(touch.position, Vector2.zero);
            return;
        }

        if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
        {
            UpdatePredictedTileFromScreenPoint(touch.position, touch.position - lastTouchPosition);
            lastTouchPosition = touch.position;
            return;
        }

        if (touch.phase == TouchPhase.Ended)
        {
            var tile = GetTileFromScreenPoint(touch.position);
            ClearPredictedTile();
            if (tile != null)
            {
                SelectTile(tile);
            }
        }
    }

    private void UpdatePredictedTileFromScreenPoint(Vector2 screenPoint, Vector2 motion)
    {
        if (tiles == null || !roundStarted || roundPaused || inputLocked || (settingsPanel != null && settingsPanel.activeSelf))
        {
            ClearPredictedTile();
            return;
        }

        var tile = GetTileFromScreenPoint(screenPoint + (motion.sqrMagnitude > 4f ? motion.normalized * (currentCellSize * 0.45f) : Vector2.zero));
        if (tile == null)
        {
            ClearPredictedTile();
            return;
        }

        if (predictedTile == tile)
        {
            return;
        }

        ClearPredictedTile();
        predictedTile = tile;
        predictedTile.SetPredicted(true);
    }

    private TileView GetTileFromScreenPoint(Vector2 screenPoint)
    {
        if (boardRect == null || tiles == null)
        {
            return null;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(boardRect, screenPoint, null, out var localPoint);
        var pitch = currentCellSize + currentCellSpacing;
        var xFromLeft = localPoint.x + boardRect.sizeDelta.x * 0.5f - currentBoardPadding;
        var yFromTop = boardRect.sizeDelta.y * 0.5f - currentBoardPadding - localPoint.y;
        if (xFromLeft < 0f || yFromTop < 0f)
        {
            return null;
        }

        var columnIndex = Mathf.FloorToInt(xFromLeft / pitch);
        var rowIndex = Mathf.FloorToInt(yFromTop / pitch);
        if (xFromLeft - columnIndex * pitch > currentCellSize || yFromTop - rowIndex * pitch > currentCellSize)
        {
            return null;
        }

        var row = rowIndex + 1;
        var column = columnIndex + 1;

        if (row < 1 || row > rows || column < 1 || column > columns || board[row, column] < 0)
        {
            return null;
        }

        return tiles[row, column];
    }

    private void StartRound()
    {
        if (roundStarted)
        {
            return;
        }

        PlayUiSound(uiClickClip);
        roundStarted = true;
        roundPaused = false;
        inputLocked = false;
        gameStartTime = Time.time;
        pausedStartedAt = 0f;
        pausedTimeTotal = 0f;
        playerTimeline.Clear();
        RecordPlayerEvent("思考中", "比赛开始，观察棋盘");
        StartCompetitors(CopyBoard(board));
        resultText.text = "比赛进行中。\n游戏中只显示 AI 的步数与积分。";
        SetStatus("比赛开始！选择两个相同符号，路径转弯不超过两次即可消除。");
        UpdateStats();
    }

    private void StartAutoSolve()
    {
        if (resultsShown || playerFinishTime > 0f || autoSolveRunning)
        {
            return;
        }

        assistedRun = true;
        PlayGameSound(autoSolveClip);
        if (!roundStarted)
        {
            StartRound();
        }

        inputLocked = true;
        autoSolveRunning = true;
        UpdateStats();
        StartCoroutine(AutoSolvePlayerBoard());
    }

    private IEnumerator AutoSolvePlayerBoard()
    {
        SetStatus(onlyRecordValidHistory ? "代打启动：本局会显示成绩，但不会写入历史记录。" : "代打启动：本局会写入历史记录，方便测试。" );
        while (!IsCleared())
        {
            while (roundPaused)
            {
                yield return null;
            }

            var move = FindAiMove(board, AiStyleAutoSolve);
            if (move == null)
            {
                ShuffleRemainingTiles(false);
                yield return null;
                continue;
            }

            var first = move.Value.First;
            var second = move.Value.Second;
            var pathDistance = GetPathDistance(move.Value.Path);
            combo++;
            var gained = Mathf.RoundToInt(ScoreForPath(move.Value.Path, combo) * AutoSolveScoreMultiplier);
            score += gained;
            moves++;
            matches++;
            playerPathDistanceTotal += pathDistance;
            playerMoves.Add(new MoveRecord("玩家", first.x, first.y, second.x, second.y, pathDistance, gained, ElapsedGameTime(), CopyBoard(board)));
            RecordPlayerEvent("代打消除", "(" + first.x + "," + first.y + ") 到 (" + second.x + "," + second.y + ")，路长" + pathDistance + "，+" + gained + "分");
            board[first.x, first.y] = -1;
            board[second.x, second.y] = -1;
            if (tiles[first.x, first.y] != null)
            {
                tiles[first.x, first.y].Clear();
            }

            if (tiles[second.x, second.y] != null)
            {
                tiles[second.x, second.y].Clear();
            }

            UpdateStats();
            yield return WaitForGameSeconds(0.03f);
        }

        autoSolveRunning = false;
        playerFinishTime = ElapsedGameTime();
        var finishBonus = (rows * columns / 2) * AutoSolveFinishBonusPerPair;
        score += finishBonus;
        PlayGameSound(victoryClip);
        RecordPlayerEvent("完成", "代打完成棋盘，最终得分" + score);
        aiFastSettlement = !waitForSlowAi;
        if (competitors.Count == 0)
        {
            ShowFinalResults();
            SetStatus(onlyRecordValidHistory ? "代打完成。本局不会写入历史记录。" : "代打完成。本局已允许写入历史记录。");
        }
        else
        {
            StartCoroutine(WaitForCompetitorsThenShowResults());
            SetStatus(waitForSlowAi ? "代打完成，正在等待 AI 自然完成。" : "代打完成，正在真实快速结算 AI。");
        }
    }

    private void TogglePauseRound()
    {
        if (!roundStarted || playerFinishTime > 0f)
        {
            return;
        }

        roundPaused = !roundPaused;
        inputLocked = roundPaused || autoSolveRunning;
        PlayUiSound(uiClickClip);

        if (roundPaused)
        {
            pausedStartedAt = Time.time;
            RecordPlayerEvent("暂停", "玩家暂停比赛");
            SetStatus("比赛已暂停。点击继续后玩家和 AI 再一起行动。");
        }
        else
        {
            if (pausedStartedAt > 0f)
            {
                pausedTimeTotal += Time.time - pausedStartedAt;
            }

            pausedStartedAt = 0f;
            RecordPlayerEvent("思考中", "比赛继续");
            SetStatus("比赛继续。");
        }

        UpdateStats();
    }

    private float ElapsedGameTime()
    {
        if (!roundStarted)
        {
            return 0f;
        }

        var pausedNow = roundPaused && pausedStartedAt > 0f ? Time.time - pausedStartedAt : 0f;
        return Mathf.Max(0f, Time.time - gameStartTime - pausedTimeTotal - pausedNow);
    }

    private AiConfig[] BuildAiConfigs()
    {
        return new[]
        {
            new AiConfig("AI-新手", 4.20f, AiStyleNovice),
            new AiConfig("AI-熟练", 2.45f, AiStyleSkilled),
            GetMasterAiConfigClean(),
        };
    }

    private AiConfig GetMasterAiConfigClean()
    {
        if (masterSpeedMode && masterScoreMode)
        {
            return new AiConfig("AI-高手(全能)", 1.45f, AiStyleAllRound);
        }

        if (masterSpeedMode)
        {
            return new AiConfig("AI-高手(速度)", 1.75f, AiStyleSpeed);
        }

        if (masterScoreMode)
        {
            return new AiConfig("AI-高手(积分)", 2.10f, AiStyleScore);
        }

        return new AiConfig("AI-高手(陪练)", 2.25f, AiStyleSkilled);
    }

    private void StartCompetitors(int[,] initialBoard)
    {
        var configs = BuildAiConfigs();

        for (var i = 0; i < CompetitorCount && i < configs.Length; i++)
        {
            if (!IsAiOpponentEnabled(i))
            {
                continue;
            }

            var competitor = new AiCompetitor(configs[i], CopyBoard(initialBoard));
            competitor.BoardStates.Add(new BoardStateRecord(0f, CopyBoard(competitor.Board)));
            competitor.Timeline.Add(new TimelineEvent(competitor.Config.Name, 0f, "思考中", "开始分析同一张棋盘"));
            competitors.Add(competitor);
            StartCoroutine(RunCompetitor(competitor));
        }
    }

    private IEnumerator RunCompetitor(AiCompetitor competitor)
    {
        yield return WaitForGameSeconds(GetAiOpeningDelay(competitor));

        while (!competitor.Finished)
        {
            while (roundPaused)
            {
                yield return null;
            }

            var fastSettling = aiFastSettlement && playerFinishTime > 0f;
            var move = FindAiMove(competitor.Board, fastSettling ? AiStyleAutoSolve : competitor.Config.Style);
            if (move == null)
            {
                competitor.AutoRefreshes++;
                RecordAiEvent(competitor, "自动刷新", "独立棋盘无解，系统自动刷新");
                if (ShuffleBoardValues(competitor.Board))
                {
                    competitor.BoardStates.Add(new BoardStateRecord(ElapsedGameTime(), CopyBoard(competitor.Board)));
                }
                yield return WaitForGameSeconds(0.25f);
                continue;
            }

            var pathDistance = GetPathDistance(move.Value.Path);
            var now = ElapsedGameTime();
            competitor.Combo = competitor.LastMatchTime <= 0f || now - competitor.LastMatchTime <= GetComboWindowSeconds() ? competitor.Combo + 1 : 1;
            competitor.LastMatchTime = now;
            var gain = ScoreForPath(move.Value.Path, competitor.Combo);
            if (fastSettling)
            {
                gain = Mathf.Max(1, Mathf.RoundToInt(gain * 0.55f));
            }

            competitor.Score += gain;
            competitor.Moves++;
            competitor.PathDistanceTotal += pathDistance;
            competitor.Records.Add(new MoveRecord(competitor.Config.Name, move.Value.First.x, move.Value.First.y, move.Value.Second.x, move.Value.Second.y, pathDistance, gain, ElapsedGameTime(), CopyBoard(competitor.Board)));
            RecordAiEvent(competitor, "执行消除", "(" + move.Value.First.x + "," + move.Value.First.y + ") 到 (" + move.Value.Second.x + "," + move.Value.Second.y + ")，路长" + pathDistance + "，+" + gain + "分");
            competitor.Board[move.Value.First.x, move.Value.First.y] = -1;
            competitor.Board[move.Value.Second.x, move.Value.Second.y] = -1;

            if (IsBoardCleared(competitor.Board))
            {
                competitor.Finished = true;
                competitor.FinishTime = ElapsedGameTime();
                RecordAiEvent(competitor, "完成", "完成棋盘，用时" + FormatTime(competitor.FinishTime));
                UpdateStats();
                if (playerFinishTime > 0f && AllCompetitorsFinished())
                {
                    ShowFinalResults();
                    inputLocked = false;
                    UpdateStats();
                    SetStatus("比赛结束！可以查看排行榜和复盘。");
                }

                yield break;
            }

            UpdateStats();
            RecordAiEvent(competitor, "思考中", "寻找下一组可消除方块");
            yield return WaitForGameSeconds(GetAiThinkingDelay(competitor));
        }
    }

    private IEnumerator WaitForGameSeconds(float seconds)
    {
        var elapsed = 0f;
        while (elapsed < seconds)
        {
            if (!roundPaused)
            {
                elapsed += Time.deltaTime;
            }

            yield return null;
        }
    }

    private float GetAiThinkingDelay(AiCompetitor competitor)
    {
        if (aiFastSettlement && playerFinishTime > 0f)
        {
            return 0.08f;
        }

        var delay = competitor.Config.Delay * Random.Range(0.90f, 1.35f);
        if (competitor.Config.Style == AiStyleNovice)
        {
            delay += Random.Range(0.60f, 1.80f);
        }
        else if (competitor.Config.Style == AiStyleSkilled && Random.value < 0.35f)
        {
            delay += Random.Range(0.35f, 1.10f);
        }
        else if (competitor.Config.Style == AiStyleScore && Random.value < 0.45f)
        {
            delay += Random.Range(0.20f, 0.70f);
        }
        else if (competitor.Config.Style == AiStyleSpeed)
        {
            delay *= Random.Range(0.72f, 0.94f);
        }
        else if (competitor.Config.Style == AiStyleAllRound)
        {
            delay *= Random.Range(0.80f, 1.05f);
        }

        return delay;
    }

    private float GetAiOpeningDelay(AiCompetitor competitor)
    {
        if (competitor.Config.Style == AiStyleNovice)
        {
            return Random.Range(2.2f, 4.0f);
        }

        if (competitor.Config.Style == AiStyleSkilled)
        {
            return Random.Range(1.2f, 2.2f);
        }

        if (competitor.Config.Style == AiStyleSpeed)
        {
            return Random.Range(0.45f, 1.05f);
        }

        if (competitor.Config.Style == AiStyleScore)
        {
            return Random.Range(0.9f, 1.8f);
        }

        return Random.Range(0.8f, 1.6f);
    }

    private IEnumerator WaitForCompetitorsThenShowResults()
    {
        while (!AllCompetitorsFinished())
        {
            yield return new WaitForSeconds(0.2f);
        }

        ShowFinalResults();
        inputLocked = false;
        UpdateStats();
        SetStatus("比赛结束！可以查看排行榜和复盘。");
    }

    private bool AllCompetitorsFinished()
    {
        for (var i = 0; i < competitors.Count; i++)
        {
            if (!competitors[i].Finished)
            {
                return false;
            }
        }

        return true;
    }

    private MoveOption? FindAiMove(int[,] aiBoard, int style)
    {
        var options = new List<MoveOption>();
        MoveOption? best = null;
        var bestValue = int.MinValue;

        for (var firstRow = 1; firstRow <= rows; firstRow++)
        {
            for (var firstColumn = 1; firstColumn <= columns; firstColumn++)
            {
                if (aiBoard[firstRow, firstColumn] < 0)
                {
                    continue;
                }

                for (var secondRow = firstRow; secondRow <= rows; secondRow++)
                {
                    for (var secondColumn = 1; secondColumn <= columns; secondColumn++)
                    {
                        if (firstRow == secondRow && secondColumn <= firstColumn)
                        {
                            continue;
                        }

                        if (aiBoard[firstRow, firstColumn] != aiBoard[secondRow, secondColumn])
                        {
                            continue;
                        }

                        var path = FindPathOnBoard(aiBoard, firstRow, firstColumn, secondRow, secondColumn);
                        if (path == null)
                        {
                            continue;
                        }

                        var option = new MoveOption(new Vector2Int(firstRow, firstColumn), new Vector2Int(secondRow, secondColumn), path);
                        options.Add(option);

                        var turns = Mathf.Max(0, path.Count - 2);
                        var distance = GetPathDistance(path);
                        var baseScore = ScoreForPath(path, 1);
                        var centerBias = -Mathf.Abs(firstRow - rows / 2) - Mathf.Abs(secondRow - rows / 2);
                        var value = ScoreAiMove(style, baseScore, distance, turns, centerBias);

                        if (best == null || value > bestValue)
                        {
                            best = option;
                            bestValue = value;
                        }
                    }
                }
            }
        }

        if (options.Count == 0)
        {
            return null;
        }

        if (style == AiStyleNovice)
        {
            return options[Random.Range(0, options.Count)];
        }

        if (style == AiStyleSkilled && Random.value < 0.28f)
        {
            return options[Random.Range(0, options.Count)];
        }

        return best;
    }

    private int ScoreAiMove(int style, int baseScore, int distance, int turns, int centerBias)
    {
        var noise = Random.Range(-12, 13);
        switch (style)
        {
            case AiStyleNovice:
                return Random.Range(-120, 121) - turns * 6 - distance + centerBias;
            case AiStyleSkilled:
                return baseScore / 3 - turns * 38 - distance * 3 + Random.Range(-35, 36);
            case AiStyleSpeed:
                return -turns * 80 - distance * 8 + baseScore / 6 + Random.Range(-8, 9);
            case AiStyleScore:
                return baseScore + distance * 14 + turns * 22 + noise;
            case AiStyleAllRound:
                return baseScore + distance * 4 - turns * 32 - distance * 2 + Random.Range(-10, 11);
            case AiStyleAutoSolve:
                return baseScore + distance * 18 + turns * 26 - distance + Random.Range(-4, 5);
            default:
                return baseScore - turns * 20 - distance * 2 + noise;
        }
    }

    private List<Vector2Int> FindPathOnBoard(int[,] sourceBoard, int startRow, int startColumn, int endRow, int endColumn)
    {
        if (startRow == endRow && startColumn == endColumn)
        {
            return null;
        }

        var points = new List<Vector2Int>
        {
            new Vector2Int(startRow, startColumn),
            new Vector2Int(endRow, endColumn),
        };
        if (IsClearSegmentOnBoard(sourceBoard, points[0], points[1], endRow, endColumn))
        {
            return points;
        }

        for (var row = 0; row < rows + 2; row++)
        {
            for (var column = 0; column < columns + 2; column++)
            {
                var corner = new Vector2Int(row, column);
                if (!IsEmptyForPathOnBoard(sourceBoard, corner.x, corner.y, endRow, endColumn))
                {
                    continue;
                }

                points = new List<Vector2Int>
                {
                    new Vector2Int(startRow, startColumn),
                    corner,
                    new Vector2Int(endRow, endColumn),
                };

                if (IsClearSegmentOnBoard(sourceBoard, points[0], points[1], endRow, endColumn) &&
                    IsClearSegmentOnBoard(sourceBoard, points[1], points[2], endRow, endColumn))
                {
                    return SimplifyPath(points);
                }
            }
        }

        for (var firstRow = 0; firstRow < rows + 2; firstRow++)
        {
            for (var firstColumn = 0; firstColumn < columns + 2; firstColumn++)
            {
                var firstCorner = new Vector2Int(firstRow, firstColumn);
                if (!IsEmptyForPathOnBoard(sourceBoard, firstCorner.x, firstCorner.y, endRow, endColumn))
                {
                    continue;
                }

                if (!IsClearSegmentOnBoard(sourceBoard, new Vector2Int(startRow, startColumn), firstCorner, endRow, endColumn))
                {
                    continue;
                }

                for (var secondRow = 0; secondRow < rows + 2; secondRow++)
                {
                    for (var secondColumn = 0; secondColumn < columns + 2; secondColumn++)
                    {
                        var secondCorner = new Vector2Int(secondRow, secondColumn);
                        if (!IsEmptyForPathOnBoard(sourceBoard, secondCorner.x, secondCorner.y, endRow, endColumn))
                        {
                            continue;
                        }

                        points = new List<Vector2Int>
                        {
                            new Vector2Int(startRow, startColumn),
                            firstCorner,
                            secondCorner,
                            new Vector2Int(endRow, endColumn),
                        };

                        if (IsClearSegmentOnBoard(sourceBoard, points[1], points[2], endRow, endColumn) &&
                            IsClearSegmentOnBoard(sourceBoard, points[2], points[3], endRow, endColumn))
                        {
                            return SimplifyPath(points);
                        }
                    }
                }
            }
        }

        return null;
    }

    private bool IsClearSegmentOnBoard(int[,] sourceBoard, Vector2Int from, Vector2Int to, int endRow, int endColumn)
    {
        if (from.x != to.x && from.y != to.y)
        {
            return false;
        }

        var rowStep = from.x == to.x ? 0 : (to.x > from.x ? 1 : -1);
        var columnStep = from.y == to.y ? 0 : (to.y > from.y ? 1 : -1);
        var row = from.x + rowStep;
        var column = from.y + columnStep;

        while (row != to.x || column != to.y)
        {
            if (!IsEmptyForPathOnBoard(sourceBoard, row, column, endRow, endColumn))
            {
                return false;
            }

            row += rowStep;
            column += columnStep;
        }

        return true;
    }

    private bool IsEmptyForPathOnBoard(int[,] sourceBoard, int row, int column, int endRow, int endColumn)
    {
        if (row < 0 || row >= rows + 2 || column < 0 || column >= columns + 2)
        {
            return false;
        }

        return sourceBoard[row, column] < 0;
    }

    private bool ShuffleBoardValues(int[,] targetBoard)
    {
        var remaining = new List<int>();
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                if (targetBoard[row, column] >= 0)
                {
                    remaining.Add(targetBoard[row, column]);
                }
            }
        }

        if (remaining.Count == 0)
        {
            return false;
        }

        for (var attempt = 0; attempt < 80; attempt++)
        {
            ShuffleList(remaining);
            var index = 0;
            for (var row = 1; row <= rows; row++)
            {
                for (var column = 1; column <= columns; column++)
                {
                    if (targetBoard[row, column] >= 0)
                    {
                        targetBoard[row, column] = remaining[index++];
                    }
                }
            }

            if (FindAiMove(targetBoard, 0) != null)
            {
                return true;
            }
        }

        return true;
    }

    private int[,] CopyBoard(int[,] sourceBoard)
    {
        var copy = new int[rows + 2, columns + 2];
        for (var row = 0; row < rows + 2; row++)
        {
            for (var column = 0; column < columns + 2; column++)
            {
                copy[row, column] = sourceBoard[row, column];
            }
        }

        return copy;
    }

    private bool IsBoardCleared(int[,] targetBoard)
    {
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                if (targetBoard[row, column] >= 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private int ScoreForPath(List<Vector2Int> path, int currentCombo)
    {
        var turns = Mathf.Max(0, path.Count - 2);
        var distance = GetPathDistance(path);
        var pathBase = 70 + distance * 10 + turns * 18;
        var comboMultiplier = 1f + Mathf.Min(2.5f, Mathf.Max(0, currentCombo - 1) * 0.18f);
        return Mathf.RoundToInt(pathBase * comboMultiplier);
    }

    private float GetComboWindowSeconds()
    {
        if (currentDifficulty == "困难")
        {
            return 3f;
        }

        if (currentDifficulty == "普通")
        {
            return 4f;
        }

        return 5f;
    }

    private void UpdateCompetitorText()
    {
        if (competitorText == null || resultText == null)
        {
            return;
        }

        if (!roundStarted)
        {
            resultText.text = "同题 AI\n等待开始";
            return;
        }

        resultText.text = BuildLeaderboardText(BuildResultEntries());
    }

    private void ShowFinalResults(bool forceRefresh = false)
    {
        if (resultsShown && !forceRefresh)
        {
            return;
        }

        resultsShown = true;
        autoSolveRunning = false;
        inputLocked = false;
        if (!assistedRun)
        {
            PlayGameSound(victoryClip);
        }
        if (sidePanelObject != null)
        {
            sidePanelObject.SetActive(true);
        }

        if (boardRect != null)
        {
            boardRect.anchoredPosition = new Vector2(-135, -122);
        }

        ApplyResponsiveLayout();

        var entries = BuildResultEntries();
        resultText.text = BuildLeaderboardText(entries);
        SaveHistoryIfValid(entries);
        ClearReviewButtons();
        UpdateStats();
    }

    private List<ResultEntry> BuildResultEntries()
    {
        var entries = new List<ResultEntry>
        {
            new ResultEntry(assistedRun ? "玩家(代打)" : "玩家", score, moves, playerFinishTime > 0f ? playerFinishTime : ElapsedGameTime(), playerMoves.Count, playerPathDistanceTotal, 0),
        };

        for (var i = 0; i < competitors.Count; i++)
        {
            var ai = competitors[i];
            entries.Add(new ResultEntry(ai.Config.Name, ai.Score, ai.Moves, ai.Finished ? ai.FinishTime : ElapsedGameTime(), ai.Records.Count, ai.PathDistanceTotal, ai.AutoRefreshes));
        }

        ApplyTimeScoreAdjustments(entries);
        return entries;
    }

    private void ApplyTimeScoreAdjustments(List<ResultEntry> entries)
    {
        if (!useScoreAdjustment || assistedRun || aiFastSettlement || entries.Count <= 1)
        {
            return;
        }

        var totalTime = 0f;
        var totalScore = 0f;
        for (var i = 0; i < entries.Count; i++)
        {
            totalTime += entries[i].Time;
            totalScore += entries[i].Score;
        }

        var averageTime = totalTime / entries.Count;
        var averageScore = totalScore / entries.Count;
        for (var i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            if (entry.Time < averageTime && entry.Score < averageScore)
            {
                var multiplier = Mathf.Clamp(averageTime / entry.Time, 1f, 2.5f);
                entries[i] = entry.WithAdjustedScore(Mathf.RoundToInt(entry.Score * multiplier), "补偿x" + multiplier.ToString("0.00"));
            }
            else if (entry.Time > averageTime && entry.Score > averageScore)
            {
                var divisor = Mathf.Clamp(entry.Time / averageTime, 1f, 2.5f);
                entries[i] = entry.WithAdjustedScore(Mathf.RoundToInt(entry.Score / divisor), "扣分/" + divisor.ToString("0.00"));
            }
        }
    }

    private string BuildLeaderboardText(List<ResultEntry> entries)
    {
        if (leaderboardMode == 0)
        {
            return BuildLiveBoardText();
        }

        var sorted = new List<ResultEntry>(entries);
        if (leaderboardMode == 1)
        {
            sorted.Sort((a, b) =>
            {
                var speedCompare = b.AverageSpeed.CompareTo(a.AverageSpeed);
                return speedCompare != 0 ? speedCompare : a.Time.CompareTo(b.Time);
            });
            return "时间榜\n" + FormatRankList(sorted, entry => FormatTime(entry.Time) + "  " + entry.AverageSpeed.ToString("0.00") + "对/秒");
        }

        if (leaderboardMode == 2)
        {
            sorted.Sort((a, b) =>
            {
                var scoreCompare = b.AdjustedScore.CompareTo(a.AdjustedScore);
                return scoreCompare != 0 ? scoreCompare : a.Time.CompareTo(b.Time);
            });
            return "积分榜\n" + FormatRankList(sorted, entry => entry.AdjustedScore + "分" + FormatAdjustment(entry));
        }

        sorted.Sort((a, b) =>
        {
            var combinedCompare = b.CombinedScore.CompareTo(a.CombinedScore);
            return combinedCompare != 0 ? combinedCompare : b.AdjustedScore.CompareTo(a.AdjustedScore);
        });
        return "综合榜\n" + FormatRankList(sorted, entry => entry.CombinedScore.ToString("0") + "综合分" + FormatAdjustment(entry));
    }

    private string BuildLiveBoardText()
    {
        var playerStatus = playerFinishTime > 0f ? "已完成" : "进行中";
        var text = "实时\n玩家 [" + playerStatus + "]\n步数 " + moves + "  积分 " + score + "\n用时 " + FormatTime(playerFinishTime > 0f ? playerFinishTime : ElapsedGameTime()) + "\n";
        for (var i = 0; i < competitors.Count; i++)
        {
            var ai = competitors[i];
            var time = ai.Finished ? FormatTime(ai.FinishTime) : FormatTime(ElapsedGameTime());
            text += ai.Config.Name + " [" + (ai.Finished ? "已完成" : "进行中") + "]\n步数 " + ai.Moves + "  积分 " + ai.Score + "\n用时 " + time + "\n";
        }

        return text;
    }

    private string FormatAdjustment(ResultEntry entry)
    {
        return string.IsNullOrEmpty(entry.AdjustmentLabel) ? string.Empty : " (" + entry.AdjustmentLabel + "，原" + entry.Score + ")";
    }

    private void SaveHistoryIfValid(List<ResultEntry> entries)
    {
        if (historySaved || !resultsShown || entries.Count == 0)
        {
            return;
        }

        var isTestRecord = assistedRun;
        if (onlyRecordValidHistory && isTestRecord)
        {
            return;
        }

        historySaved = true;

        var key = GetHistoryKey(competitors.Count == 0 ? "solo" : "versus", currentDifficulty);
        AppendHistoryLine(key, BuildHistoryLine(entries, isTestRecord));
    }

    private string BuildHistoryLine(List<ResultEntry> entries, bool isTestRecord)
    {
        var stamp = System.DateTime.Now.ToString("MM-dd HH:mm");
        var mode = competitors.Count == 0 ? "个人" : "对战";
        var text = stamp + "  " + currentDifficulty + "  " + mode + "  " + (isTestRecord ? "测试局" : "有效局");

        if (competitors.Count == 0)
        {
            var player = entries[0];
            if (assistedRun)
            {
                return text + "\n玩家(代打) | 积分 " + player.AdjustedScore + " | 综合 " + player.CombinedScore.ToString("0");
            }

            return text + "\n玩家 | 总用时 " + FormatTime(player.Time) +
                " | 平均/对 " + FormatTime(player.Time / player.PairCount) +
                " | 最快/对 " + FormatTime(GetFastestPairTime(playerMoves)) +
                " | 最慢/对 " + FormatTime(GetSlowestPairTime(playerMoves)) +
                " | 积分 " + player.AdjustedScore +
                " | 综合 " + player.CombinedScore.ToString("0");
        }

        var sorted = new List<ResultEntry>(entries);
        sorted.Sort((a, b) => b.CombinedScore.CompareTo(a.CombinedScore));
        text += "\n综合榜:";
        for (var i = 0; i < sorted.Count; i++)
        {
            text += " " + (i + 1) + "." + sorted[i].Name + " " + sorted[i].CombinedScore.ToString("0");
        }

        if (assistedRun || aiFastSettlement)
        {
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (assistedRun && entry.Name.StartsWith("玩家"))
                {
                    text += "\n" + entry.Name + " | 积分 " + entry.AdjustedScore + " | 综合 " + entry.CombinedScore.ToString("0");
                }
                else if (!aiFastSettlement)
                {
                    text += "\n" + entry.Name + " | 用时 " + FormatTime(entry.Time) + " | 综合 " + entry.CombinedScore.ToString("0");
                }
                else
                {
                    text += "\n" + entry.Name + " | 综合 " + entry.CombinedScore.ToString("0");
                }
            }

            return text;
        }

        for (var i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            var records = GetRecordsForResultEntry(entry.Name);
            text += "\n" + entry.Name +
                " | 用时 " + FormatTime(entry.Time) +
                " | 平均/对 " + FormatTime(entry.Time / entry.PairCount) +
                " | 最快/对 " + FormatTime(GetFastestPairTime(records)) +
                " | 最慢/对 " + FormatTime(GetSlowestPairTime(records)) +
                " | 积分 " + entry.AdjustedScore +
                " | 综合 " + entry.CombinedScore.ToString("0");
        }

        return text;
    }

    private void AppendHistoryLine(string key, string line)
    {
        var lines = GetHistoryLines(key);
        lines.Insert(0, line);
        while (lines.Count > MaxHistoryLinesPerCategory)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        try
        {
            PlayerPrefs.SetString(key, string.Join("\n", EncodeHistoryLines(lines)));
            PlayerPrefs.Save();
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("保存历史记录失败: " + exception.Message);
            SetStatus("历史记录保存失败，本局仍可正常继续。");
        }
    }

    private List<MoveRecord> GetRecordsForResultEntry(string name)
    {
        if (name.StartsWith("玩家"))
        {
            return playerMoves;
        }

        for (var i = 0; i < competitors.Count; i++)
        {
            if (competitors[i].Config.Name == name)
            {
                return competitors[i].Records;
            }
        }

        return playerMoves;
    }

    private float GetFastestPairTime(List<MoveRecord> records)
    {
        if (records == null || records.Count == 0)
        {
            return 0f;
        }

        var fastest = float.MaxValue;
        var previous = 0f;
        for (var i = 0; i < records.Count; i++)
        {
            var interval = Mathf.Max(0.01f, records[i].Time - previous);
            fastest = Mathf.Min(fastest, interval);
            previous = records[i].Time;
        }

        return fastest;
    }

    private float GetSlowestPairTime(List<MoveRecord> records)
    {
        if (records == null || records.Count == 0)
        {
            return 0f;
        }

        var slowest = 0f;
        var previous = 0f;
        for (var i = 0; i < records.Count; i++)
        {
            var interval = Mathf.Max(0.01f, records[i].Time - previous);
            slowest = Mathf.Max(slowest, interval);
            previous = records[i].Time;
        }

        return slowest;
    }

    private List<string> GetHistoryLines(string key)
    {
        var raw = PlayerPrefs.GetString(key, string.Empty);
        var lines = new List<string>();
        if (string.IsNullOrEmpty(raw))
        {
            return lines;
        }

        var split = raw.Split('\n');
        for (var i = 0; i < split.Length; i++)
        {
            if (!string.IsNullOrEmpty(split[i]))
            {
                lines.Add(DecodeHistoryLine(split[i]));
            }
        }

        return lines;
    }

    private List<string> EncodeHistoryLines(List<string> lines)
    {
        var encoded = new List<string>();
        for (var i = 0; i < lines.Count; i++)
        {
            encoded.Add(lines[i].Replace("\\", "\\\\").Replace("\n", "\\n"));
        }

        return encoded;
    }

    private string DecodeHistoryLine(string line)
    {
        return line.Replace("\\n", "\n").Replace("\\\\", "\\");
    }

    private void ShowHistory(string mode, string difficulty)
    {
        currentHistoryKey = GetHistoryKey(mode, difficulty);
        selectedHistoryRows.Clear();
        if (historyPanel == null)
        {
            return;
        }

        historyPanel.SetActive(true);
        historyPanel.transform.SetAsLastSibling();
        PlayUiSound(panelOpenClip);
        historyTitleText.text = (mode == "solo" ? "个人" : "对战") + difficulty + "历史";
        RefreshHistoryContent();
    }

    private void RefreshHistoryContent()
    {
        if (historyListContent == null)
        {
            return;
        }

        for (var i = historyListContent.childCount - 1; i >= 0; i--)
        {
            Destroy(historyListContent.GetChild(i).gameObject);
        }

        var lines = GetHistoryLines(currentHistoryKey);
        FitHistoryPanelWidth(lines);
        if (lines.Count == 0)
        {
            var emptyText = onlyRecordValidHistory ?
                "暂无有效对局记录。\n关闭“仅记录有效对局”后，代打和快速结算局也会写入这里。" :
                "暂无对局记录。\n当前会记录有效局、代打局和快速结算局，便于测试。";
            CreateHistoryEmptyRow(emptyText);
            FitHistoryListContent();
            return;
        }

        for (var i = 0; i < lines.Count; i++)
        {
            CreateHistoryRow(i, lines[i]);
        }

        FitHistoryListContent();
    }

    private void RequestDeleteSelectedHistory()
    {
        if (selectedHistoryRows.Count == 0)
        {
            SetStatus("请先勾选要删除的历史记录。");
            return;
        }

        pendingClearAllHistory = false;
        pendingClearEveryHistory = false;
        pendingScoreAdjustmentToggle = false;
        ShowHistoryConfirm("确认删除", "确定删除已勾选的 " + selectedHistoryRows.Count + " 条记录吗？");
    }

    private void RequestClearCurrentHistory()
    {
        if (GetHistoryLines(currentHistoryKey).Count == 0)
        {
            SetStatus("当前分类没有可删除的历史记录。");
            return;
        }

        pendingClearAllHistory = true;
        pendingClearEveryHistory = false;
        pendingScoreAdjustmentToggle = false;
        ShowHistoryConfirm("确认删除", "确定删除当前分类的全部历史记录吗？");
    }

    private void RequestClearAllHistory()
    {
        pendingClearAllHistory = false;
        pendingClearEveryHistory = true;
        pendingScoreAdjustmentToggle = false;
        ShowHistoryConfirm("确认删除", "确定删除六个分类里的全部历史记录吗？");
    }

    private void ShowHistoryConfirm(string title, string message)
    {
        historyDeleteConfirmTitleText.text = title;
        historyDeleteConfirmText.text = message;
        historyDeleteConfirmPanel.SetActive(true);
        historyDeleteConfirmPanel.transform.SetAsLastSibling();
    }

    private void ConfirmHistoryDelete()
    {
        if (pendingScoreAdjustmentToggle)
        {
            ToggleScoreAdjustment();
        }
        else if (pendingClearEveryHistory)
        {
            ClearEveryHistoryKey();
        }
        else if (pendingClearAllHistory)
        {
            PlayerPrefs.DeleteKey(currentHistoryKey);
        }
        else
        {
            var lines = GetHistoryLines(currentHistoryKey);
            for (var i = lines.Count - 1; i >= 0; i--)
            {
                if (selectedHistoryRows.Contains(i))
                {
                    lines.RemoveAt(i);
                }
            }

            if (lines.Count == 0)
            {
                PlayerPrefs.DeleteKey(currentHistoryKey);
            }
            else
            {
                PlayerPrefs.SetString(currentHistoryKey, string.Join("\n", EncodeHistoryLines(lines)));
            }
        }

        PlayerPrefs.Save();
        selectedHistoryRows.Clear();
        pendingClearAllHistory = false;
        pendingClearEveryHistory = false;
        pendingScoreAdjustmentToggle = false;
        historyDeleteConfirmPanel.SetActive(false);
        if (historyPanel != null && historyPanel.activeSelf)
        {
            RefreshHistoryContent();
        }
    }

    private void ClearEveryHistoryKey()
    {
        PlayerPrefs.DeleteKey(GetHistoryKey("solo", "简单"));
        PlayerPrefs.DeleteKey(GetHistoryKey("solo", "普通"));
        PlayerPrefs.DeleteKey(GetHistoryKey("solo", "困难"));
        PlayerPrefs.DeleteKey(GetHistoryKey("versus", "简单"));
        PlayerPrefs.DeleteKey(GetHistoryKey("versus", "普通"));
        PlayerPrefs.DeleteKey(GetHistoryKey("versus", "困难"));
    }

    private void CreateHistoryEmptyRow(string message)
    {
        var row = CreatePanel("History Empty Row", historyListContent, new Color(0.12f, 0.14f, 0.18f, 0.85f)).rectTransform;
        row.sizeDelta = new Vector2(0, 78);
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = 78;
        var text = CreateText("History Empty Text", row, message, 15, FontStyle.Normal, new Color(0.90f, 0.94f, 0.98f));
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(12, 8);
        text.rectTransform.offsetMax = new Vector2(-12, -8);
        text.alignment = TextAnchor.MiddleLeft;
    }

    private void CreateHistoryRow(int index, string line)
    {
        var row = CreatePanel("History Row " + index, historyListContent, new Color(0.12f, 0.14f, 0.18f, 0.88f)).rectTransform;
        var usableWidth = historyPanelRect != null ? Mathf.Max(420f, historyPanelRect.sizeDelta.x - 120f) : 640f;
        var charsPerLine = Mathf.Max(34f, usableWidth / 12f);
        var rawLines = line.Split('\n');
        var estimatedLines = 0;
        for (var i = 0; i < rawLines.Length; i++)
        {
            estimatedLines += Mathf.Max(1, Mathf.CeilToInt(rawLines[i].Length / charsPerLine));
        }

        estimatedLines = Mathf.Clamp(estimatedLines, 1, 12);
        var rowHeight = 34f + estimatedLines * 22f;
        row.sizeDelta = new Vector2(0, rowHeight);
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = rowHeight;

        var toggleButton = CreateButton("History Toggle " + index, row, selectedHistoryRows.Contains(index) ? "✓" : "", new Color(0.18f, 0.28f, 0.40f));
        var toggleRect = toggleButton.GetComponent<RectTransform>();
        SetAnchor(toggleRect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        toggleRect.anchoredPosition = new Vector2(8, 0);
        toggleRect.sizeDelta = new Vector2(34, 34);
        toggleButton.onClick.AddListener(() =>
        {
            if (selectedHistoryRows.Contains(index))
            {
                selectedHistoryRows.Remove(index);
            }
            else
            {
                selectedHistoryRows.Add(index);
            }

            RefreshHistoryContent();
        });

        var text = CreateText("History Row Text", row, (index + 1) + ". " + line, 14, FontStyle.Normal, new Color(0.90f, 0.94f, 0.98f));
        SetAnchor(text.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        text.rectTransform.offsetMin = new Vector2(52, 5);
        text.rectTransform.offsetMax = new Vector2(-8, -5);
        text.alignment = TextAnchor.MiddleLeft;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
    }

    private void FitHistoryListContent()
    {
        if (historyListContent == null)
        {
            return;
        }

        var layout = historyListContent.GetComponent<VerticalLayoutGroup>();
        var height = layout.padding.vertical + Mathf.Max(0, historyListContent.childCount - 1) * layout.spacing;
        for (var i = 0; i < historyListContent.childCount; i++)
        {
            var child = historyListContent.GetChild(i) as RectTransform;
            if (child != null)
            {
                height += child.sizeDelta.y;
            }
        }

        historyListContent.sizeDelta = new Vector2(0, height);
    }

    private void FitHistoryPanelWidth(List<string> lines)
    {
        if (historyPanelRect == null)
        {
            return;
        }

        var longest = 0;
        for (var i = 0; i < lines.Count; i++)
        {
            longest = Mathf.Max(longest, lines[i].Length);
        }

        var targetWidth = Mathf.Clamp(560f + longest * 3.2f, 620f, Application.isMobilePlatform ? 680f : 1120f);
        historyPanelRect.sizeDelta = new Vector2(targetWidth, 520);
    }

    private string GetHistoryKey(string mode, string difficulty)
    {
        if (difficulty == "困难")
        {
            return "llk_history_" + mode + "_hard";
        }

        if (difficulty == "普通")
        {
            return "llk_history_" + mode + "_normal";
        }

        return "llk_history_" + mode + "_easy";
    }

    private string GetDifficultyLabel(int currentRows, int currentColumns, int currentTypes)
    {
        if (currentRows >= 8 || currentColumns >= 12 || currentTypes >= 30)
        {
            return "困难";
        }

        if (currentRows >= 7 || currentColumns >= 10 || currentTypes >= 18)
        {
            return "普通";
        }

        return "简单";
    }

    private string FormatRankList(List<ResultEntry> entries, System.Func<ResultEntry, string> detail)
    {
        var text = string.Empty;
        for (var i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            text += (i + 1) + ". " + entry.Name + "  " + detail(entry) + "\n";
        }

        return text;
    }

    private void BuildReviewButtons()
    {
        if (reviewButtonsPanel == null)
        {
            return;
        }

        reviewButtonsPanel.gameObject.SetActive(true);
        ClearReviewButtons();

        if (watchActive || watchSelectorOpen)
        {
            EnsureWatchSubjects();
            for (var i = 0; i < competitors.Count; i++)
            {
                if (!competitors[i].Finished)
                {
                    CreateReviewSubjectButton(competitors[i].Config.Name);
                }
            }

            CreateReviewButton(watchActive ? "刷新" : "开始观战", StartWatchFromSelection);
            CreateReviewButton("退出", ExitWatch);
            CreateReviewButton("回放自己", ReplayPlayerFromWatch);
            FitReviewButtonsPanel();
            return;
        }

        if (replaySubjects.Count == 0)
        {
            replaySubjects.Add("玩家");
        }

        CreateReviewSubjectButton("玩家");
        for (var i = 0; i < competitors.Count; i++)
        {
            CreateReviewSubjectButton(competitors[i].Config.Name);
        }

        CreateReviewButton("开始", StartReplayFromSelection);
        CreateReviewButton(replayPlaying ? "暂停" : "播放", ToggleReplayPlayback);
        CreateReviewButton("退出", ExitReplay);
        FitReviewButtonsPanel();
    }

    private void CreateReviewSubjectButton(string subject)
    {
        var selected = replaySubjects.Contains(subject);
        CreateReviewButton((selected ? "✓" : "□") + subject.Replace("AI-", ""), () => ToggleReplaySubject(subject));
    }

    private void CreateReviewButton(string label, UnityEngine.Events.UnityAction action)
    {
        var button = CreateButton("Review " + label, reviewButtonsPanel, label.Replace("AI-", ""), new Color(0.26f, 0.38f, 0.52f));
        button.onClick.AddListener(action);
    }

    private void ToggleReplaySubject(string subject)
    {
        if ((watchActive || watchSelectorOpen) && !IsUnfinishedCompetitor(subject))
        {
            SetStatus("该对象已经完成，不能加入实时观战。");
            return;
        }

        if (replaySubjects.Contains(subject))
        {
            if (replaySubjects.Count <= 1)
            {
                SetStatus("至少保留一个复盘对象。");
                return;
            }

            replaySubjects.Remove(subject);
        }
        else if (replaySubjects.Count < (watchActive || watchSelectorOpen ? 3 : 4))
        {
            replaySubjects.Add(subject);
        }
        else
        {
            SetStatus(watchActive || watchSelectorOpen ? "最多同时观战三位 AI。" : "最多同时选择四个复盘对象。");
        }

        BuildReviewButtons();
        if (watchActive)
        {
            ConfigureReplayStageFrame();
            BuildReplayBoards();
            RenderWatch();
        }
        else if (watchSelectorOpen)
        {
            RenderWatchSelection();
        }
        else if (replayActive)
        {
            ConfigureReplayStageFrame();
            BuildReplayBoards();
            RenderReplay(replayTitle);
        }
        else
        {
            RenderReplaySelection();
        }
    }

    private void FitReviewButtonsPanel()
    {
        if (reviewButtonsPanel == null)
        {
            return;
        }

        var layout = reviewButtonsPanel.GetComponent<GridLayoutGroup>();
        var columns = Mathf.Max(1, layout.constraintCount);
        var rowsCount = Mathf.CeilToInt(reviewButtonsPanel.childCount / (float)columns);
        var height = layout.padding.vertical + rowsCount * layout.cellSize.y + Mathf.Max(0, rowsCount - 1) * layout.spacing.y;
        reviewButtonsPanel.sizeDelta = new Vector2(reviewButtonsPanel.sizeDelta.x, height);
        UpdateSidePanelTextInset();
    }

    private void UpdateSidePanelTextInset()
    {
        if (resultText == null)
        {
            return;
        }

        var topInset = 92f;
        resultText.rectTransform.offsetMin = new Vector2(10, 10);
        resultText.rectTransform.offsetMax = new Vector2(-10, -topInset);
    }

    private void ClearReviewButtons()
    {
        if (reviewButtonsPanel == null)
        {
            return;
        }

        for (var i = reviewButtonsPanel.childCount - 1; i >= 0; i--)
        {
            Destroy(reviewButtonsPanel.GetChild(i).gameObject);
        }

        reviewButtonsPanel.sizeDelta = new Vector2(reviewButtonsPanel.sizeDelta.x, 0);
        UpdateSidePanelTextInset();
    }

    private void HideReviewControls()
    {
        ClearReviewButtons();
        replaySelectorOpen = false;
        watchSelectorOpen = false;
        if (reviewButtonsPanel != null)
        {
            reviewButtonsPanel.gameObject.SetActive(false);
        }

        if (replayInfoObject != null)
        {
            replayInfoObject.SetActive(false);
        }

        UpdateSidePanelTextInset();
    }

    private void StartSingleReplay(string owner)
    {
        replaySubjects.Clear();
        replaySubjects.Add(owner);
        StartReplay(owner + " 单人时间轴复盘");
    }

    private void StartPlayerReplayFromWatch()
    {
        watchActive = false;
        watchSelectorOpen = false;
        ClearPlaybackSurface(false);
        replaySubjects.Clear();
        replaySubjects.Add("玩家");
        replaySubjects.Clear();
        replaySubjects.Add("玩家");
        StartReplay("玩家 单人复盘");
    }

    private void ReplayPlayerFromWatch()
    {
        watchActive = false;
        watchSelectorOpen = false;
        ClearPlaybackSurface(false);
        replaySubjects.Clear();
        replaySubjects.Add("玩家");
        StartReplay("玩家 单人复盘");
    }

    private void ToggleReplayToolbar()
    {
        if (Application.isMobilePlatform)
        {
            SetStatus("手机端默认关闭观战与复盘面板，避免遮挡操作。");
            return;
        }

        if (watchActive)
        {
            ExitWatch();
            return;
        }

        if (replayActive)
        {
            ExitReplay();
            return;
        }

        if (replaySelectorOpen || watchSelectorOpen)
        {
            HideReviewControls();
            replaySubjects.Clear();
            ApplyResponsiveLayout();
            UpdateStats();
            SetStatus("已关闭复盘/观战菜单。");
            return;
        }

        if (ShouldOfferWatch())
        {
            OpenWatchSelector();
            return;
        }

        StartReplayFromToolbar();
    }

    private void OpenWatchSelector()
    {
        replaySubjects.Clear();
        EnsureWatchSubjects();
        watchSelectorOpen = true;
        replaySelectorOpen = false;
        if (sidePanelObject != null)
        {
            sidePanelObject.SetActive(true);
        }

        BuildReviewButtons();
        ApplyResponsiveLayout();
        RenderWatchSelection();
    }

    private void StartReplayFromToolbar()
    {
        if (Application.isMobilePlatform)
        {
            SetStatus("手机端默认关闭观战与复盘面板，避免遮挡操作。");
            return;
        }

        if (watchActive)
        {
            SetStatus("正在观战，可用上方按钮切换对象或退出。");
            return;
        }

        if (replayActive)
        {
            ExitReplay();
            return;
        }

        if (replaySelectorOpen || watchSelectorOpen)
        {
            HideReviewControls();
            replaySubjects.Clear();
            ApplyResponsiveLayout();
            UpdateStats();
            SetStatus(watchSelectorOpen ? "观战选择已打开，勾选对象后点击开始。" : "复盘选择已打开，勾选对象后点击开始。");
            return;
        }

        if (ShouldOfferWatch())
        {
            replaySubjects.Clear();
            EnsureWatchSubjects();
            watchSelectorOpen = true;
            replaySelectorOpen = false;
            if (sidePanelObject != null)
            {
                sidePanelObject.SetActive(true);
            }

            BuildReviewButtons();
            ApplyResponsiveLayout();
            RenderWatchSelection();
            return;
        }

        if (!resultsShown && playerFinishTime <= 0f)
        {
            SetStatus("本局结束后才能复盘。");
            return;
        }

        if (replaySubjects.Count == 0)
        {
            replaySubjects.Add("玩家");
        }

        if (sidePanelObject != null)
        {
            sidePanelObject.SetActive(true);
        }

        BuildReviewButtons();
        replaySelectorOpen = true;
        ApplyResponsiveLayout();
        RenderReplaySelection();
        SetStatus("勾选要复盘的对象，然后点开始。");
    }

    private void EnsureWatchSubjects()
    {
        for (var i = replaySubjects.Count - 1; i >= 0; i--)
        {
            if (!IsUnfinishedCompetitor(replaySubjects[i]))
            {
                replaySubjects.RemoveAt(i);
            }
        }

        if (replaySubjects.Count > 0)
        {
            return;
        }

        for (var i = 0; i < competitors.Count; i++)
        {
            if (!competitors[i].Finished && replaySubjects.Count < 3)
            {
                replaySubjects.Add(competitors[i].Config.Name);
            }
        }
    }

    private bool IsUnfinishedCompetitor(string subject)
    {
        for (var i = 0; i < competitors.Count; i++)
        {
            if (competitors[i].Config.Name == subject)
            {
                return !competitors[i].Finished;
            }
        }

        return false;
    }

    private void RenderWatchSelection()
    {
        var text = "观战对象\n";
        for (var i = 0; i < replaySubjects.Count; i++)
        {
            text += "✓" + replaySubjects[i] + "\n";
        }

        text += "\n只显示仍在进行中的 AI，可同时勾选 1 到 3 位。";
        if (replayInfoText != null)
        {
            replayInfoText.text = text;
        }
    }

    private void StartWatchFromSelection()
    {
        EnsureWatchSubjects();
        if (replaySubjects.Count == 0)
        {
            SetStatus("没有可观战对象，所有 AI 都已完成。");
            ExitWatch();
            return;
        }

        watchActive = true;
        watchSelectorOpen = false;
        replayActive = false;
        replayPlaying = false;
        inputLocked = true;
        bufferedTiles.Clear();
        if (boardRect != null)
        {
            boardRect.gameObject.SetActive(false);
        }

        if (replayStageObject != null)
        {
            replayStageObject.SetActive(true);
        }

        ConfigureReplayStageFrame();
        BuildReplayBoards();
        BuildReviewButtons();
        RenderWatch();
        ApplyResponsiveLayout();
        SetStatus("正在观战 AI 实时操作。所有人完成后可进入复盘。");
    }

    private void StartReplayFromSelection()
    {
        if (replaySubjects.Count == 0)
        {
            replaySubjects.Add("玩家");
        }

        var title = replaySubjects.Count == 1 ? replaySubjects[0] + " 单人复盘" : replaySubjects.Count + "人同步复盘";
        StartReplay(title);
    }

    private void RenderReplaySelection()
    {
        var text = "复盘对象\n";
        for (var i = 0; i < replaySubjects.Count; i++)
        {
            text += "✓" + replaySubjects[i] + "\n";
        }

        text += "\n只会显示本局实际参赛对象。播放中也可以点对象按钮实时筛选，最多四个。";
        if (replayInfoText != null)
        {
            replayInfoText.text = text;
        }
    }

    private void StartReplay(string title)
    {
        watchActive = false;
        watchSelectorOpen = false;
        replayActive = true;
        replaySelectorOpen = false;
        replayPlaying = false;
        replayTitle = title;
        inputLocked = true;
        bufferedTiles.Clear();
        replayTime = 0f;
        replayDuration = Mathf.Max(1f, GetReplayDuration());
        if (boardRect != null)
        {
            boardRect.gameObject.SetActive(false);
        }

        if (replayStageObject != null)
        {
            replayStageObject.SetActive(true);
        }

        ConfigureReplayStageFrame();
        BuildReplayBoards();
        BuildReviewButtons();
        RenderReplay(title);
    }

    private void ToggleReplayPlayback()
    {
        if (!replayActive)
        {
            StartReplayFromSelection();
            return;
        }

        replayPlaying = !replayPlaying;
        BuildReviewButtons();
        UpdateStats();
        if (replayPlaying)
        {
            if (replayRoutine != null)
            {
                StopCoroutine(replayRoutine);
            }

            replayRoutine = StartCoroutine(ReplayClock());
        }
    }

    private IEnumerator ReplayClock()
    {
        while (replayActive && replayPlaying)
        {
            replayTime += Time.deltaTime;
            if (replayTime >= replayDuration)
            {
                replayTime = replayDuration;
                replayPlaying = false;
                BuildReviewButtons();
                UpdateStats();
            }

            RenderReplay(replayTitle);
            yield return null;
        }
    }

    private void ExitReplay()
    {
        replayActive = false;
        replayPlaying = false;
        if (replayRoutine != null)
        {
            StopCoroutine(replayRoutine);
            replayRoutine = null;
        }

        RestoreFinalPlayerBoard();
        ClearPlaybackSurface(true);
        replaySubjects.Clear();
        resultText.text = BuildLeaderboardText(BuildResultEntries());
        ApplyResponsiveLayout();
        inputLocked = false;
        UpdateStats();
        SetStatus("已退出复盘。再次点击复盘可重新选择对象。");
    }

    private void ExitWatch()
    {
        watchActive = false;
        watchSelectorOpen = false;
        ClearPlaybackSurface(true);
        replaySubjects.Clear();
        resultText.text = BuildLeaderboardText(BuildResultEntries());
        ApplyResponsiveLayout();
        inputLocked = false;
        UpdateStats();
        SetStatus(AllCompetitorsFinished() ? "所有 AI 已完成，可以复盘。" : "已退出观战。");
    }

    private void RenderWatch()
    {
        RenderReplayBoards();
        var text = "实时观战\n";
        for (var i = 0; i < replaySubjects.Count; i++)
        {
            text += "✓" + replaySubjects[i] + "\n";
        }

        text += "\n勾选对象会实时改变分屏。";
        if (replayInfoText != null)
        {
            replayInfoText.text = text;
        }
    }

    private void RenderReplay(string title)
    {
        RenderReplayBoards();
        var wholeSecond = Mathf.FloorToInt(replayTime);
        var text = title + "\n时间：" + FormatTime(replayTime) + " / " + FormatTime(replayDuration) + "\n";
        text += replayPlaying ? "状态：播放中\n\n" : "状态：暂停\n\n";

        for (var i = 0; i < replaySubjects.Count; i++)
        {
            var subject = replaySubjects[i];
            var status = GetTimelineStatus(subject, wholeSecond);
            text += subject + "：" + status + "\n";
        }

        text += "\n复盘说明：勾选对象会实时改变分屏。播放中也可以筛选显示对象。";
        if (replayInfoText != null)
        {
            replayInfoText.text = text;
        }
    }

    private void BuildReplayBoards()
    {
        ClearReplayBoards();
        if (replayStageRect == null)
        {
            return;
        }

        ConfigureReplayStageFrame();
        var count = Mathf.Clamp(replaySubjects.Count, 1, 4);
        for (var i = 0; i < count; i++)
        {
            var view = CreateReplayBoardView(replaySubjects[i]);
            replayBoardViews.Add(view);
        }

        LayoutReplayBoards();
        RenderReplayBoards();
    }

    private void ConfigureReplayStageFrame()
    {
        if (replayStageRect == null)
        {
            return;
        }

        var boardSize = boardRect != null ? boardRect.sizeDelta : new Vector2(560, 420);
        var count = Mathf.Clamp(replaySubjects.Count, 1, 4);
        if (count == 1)
        {
            replayStageRect.sizeDelta = boardSize + new Vector2(24f, 24f);
            replayStageRect.anchoredPosition = boardRect != null ? boardRect.anchoredPosition + new Vector2(0f, -22f) : new Vector2(-115, -144);
        }
        else
        {
            float topMargin = 22f;
            float bottomMargin = 14f;
            float gap = 10f;

            int cols = Mathf.Min(2, count);
            int rows = Mathf.CeilToInt(count / (float)cols);

            float stageHeightLimit = 390f;
            float subHeight = (stageHeightLimit - topMargin - bottomMargin - (rows - 1) * gap) / rows;
            subHeight = Mathf.Clamp(subHeight, 150f, boardSize.y * 0.72f);

            float totalHeight =
                topMargin +
                rows * subHeight +
                (rows - 1) * gap +
                bottomMargin;

            float availWidth =
                Mathf.Max(820f, boardSize.x + 220f);

            replayStageRect.sizeDelta =
                new Vector2(availWidth, totalHeight);

            replayStageRect.anchoredPosition =
                new Vector2(-115, -300f + totalHeight * 0.5f);
        }
    }

    private ReplayBoardView CreateReplayBoardView(string subject)
    {
        var root = CreatePanel("Replay Board " + subject, replayStageRect, new Color(0.16f, 0.18f, 0.22f, 0.98f)).rectTransform;
        var title = CreateText("Replay Board Title", root, subject, 16, FontStyle.Bold, Color.white);
        SetAnchor(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        title.rectTransform.anchoredPosition = new Vector2(0, -16);
        title.rectTransform.sizeDelta = new Vector2(-16, 24);

        var grid = new GameObject("Replay Board Grid", typeof(RectTransform), typeof(GridLayoutGroup)).GetComponent<RectTransform>();
        grid.SetParent(root, false);
        SetAnchor(grid, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        grid.anchoredPosition = new Vector2(0, -16);
        var gridLayout = grid.GetComponent<GridLayoutGroup>();
        gridLayout.spacing = new Vector2(3f, 3f);
        gridLayout.padding = new RectOffset(4, 4, 4, 4);
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = columns;

        var cells = new Image[rows + 2, columns + 2];
        var labels = new Text[rows + 2, columns + 2];
        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                var cell = CreatePanel("Replay Cell " + row + "," + column, grid, new Color(0.18f, 0.20f, 0.24f));
                var label = CreateText("Replay Cell Label", cell.transform, string.Empty, 12, FontStyle.Bold, Color.white);
                Stretch(label.rectTransform);
                cells[row, column] = cell;
                labels[row, column] = label;
            }
        }

        return new ReplayBoardView(subject, root, grid, gridLayout, cells, labels);
    }

    private void LayoutReplayBoards()
    {
        if (replayStageRect == null)
        {
            return;
        }

        var count = replayBoardViews.Count;
        if (count == 0)
        {
            return;
        }

        var gap = 12f;
        var stageWidth = replayStageRect.sizeDelta.x;
        var stageHeight = replayStageRect.sizeDelta.y;
        for (var i = 0; i < count; i++)
        {
            var rect = replayBoardViews[i].Root;
            SetAnchor(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            if (count == 1)
            {
                var boardSize = boardRect != null ? boardRect.sizeDelta : new Vector2(stageWidth - 32f, stageHeight - 32f);
                rect.sizeDelta = boardSize;
                rect.anchoredPosition = Vector2.zero;
            }
            else if (count == 2)
            {
                rect.sizeDelta = new Vector2((stageWidth - gap * 3f) * 0.5f, stageHeight - 32f);
                rect.anchoredPosition = new Vector2(i == 0 ? -(rect.sizeDelta.x + gap) * 0.5f : (rect.sizeDelta.x + gap) * 0.5f, 0);
            }
            else
            {
                float topMargin = 22f;
                float bottomMargin = 14f;
                float gapLocal = 10f;

                int cols = 2;
                int rows = Mathf.CeilToInt(count / (float)cols);

                float subWidth =
                    (stageWidth - gapLocal * 3f) * 0.5f;

                float availHeight =
                    stageHeight -
                    topMargin -
                    bottomMargin -
                    gapLocal * (rows - 1);

                float subHeight =
                    availHeight / rows;

                rect.sizeDelta =
                    new Vector2(subWidth, subHeight);

                int col = i % 2;
                int row = i / 2;

                float xPos =
                    col == 0
                        ? -(subWidth + gapLocal) * 0.5f
                        : (subWidth + gapLocal) * 0.5f;

                float yPos = (stageHeight * 0.5f - topMargin - subHeight * 0.5f) - row * (subHeight + gapLocal);

                rect.anchoredPosition =
                    new Vector2(xPos, yPos);
            }
            FitReplayBoardGrid(replayBoardViews[i]);
        }
    }

    private void FitReplayBoardGrid(ReplayBoardView view)
    {
        var availableWidth = view.Root.sizeDelta.x - 18f;
        var availableHeight = view.Root.sizeDelta.y - 48f;
        float titleHeight = 28f;

        float realAvailableHeight =
            view.Root.sizeDelta.y -
            titleHeight -
            10f;

        var cell = Mathf.Min(
            (availableWidth - (columns - 1) * 3f - 8f) / columns,
            (realAvailableHeight - (rows - 1) * 3f - 8f) / rows
        );

        cell = Mathf.Max(
            12f,
            Mathf.Min(cell, 58f)
        );
        cell = Mathf.Max(12f, cell);
        view.GridLayout.cellSize = new Vector2(cell, cell);
        view.Grid.sizeDelta = new Vector2(columns * cell + (columns - 1) * 3f + 8f, rows * cell + (rows - 1) * 3f + 8f);
    }

    private void ClearReplayBoards()
    {
        for (var i = 0; i < replayBoardViews.Count; i++)
        {
            if (replayBoardViews[i].Root != null)
            {
                replayBoardViews[i].Root.gameObject.SetActive(false);
                Destroy(replayBoardViews[i].Root.gameObject);
            }
        }

        replayBoardViews.Clear();
    }

    private void ClearPlaybackSurface(bool showMainBoard)
    {
        ClearReplayBoards();
        HideReviewControls();
        if (replayStageObject != null)
        {
            replayStageObject.SetActive(false);
        }

        if (boardRect != null)
        {
            boardRect.gameObject.SetActive(showMainBoard);
        }

        if (replayInfoObject != null)
        {
            replayInfoObject.SetActive(false);
        }
    }

    private void RenderReplayBoards()
    {
        for (var i = 0; i < replayBoardViews.Count; i++)
        {
            if (watchActive)
            {
                RenderLiveBoard(replayBoardViews[i]);
            }
            else
            {
                RenderReplayBoard(replayBoardViews[i]);
            }
        }
    }

    private void RenderLiveBoard(ReplayBoardView view)
    {
        var liveBoard = GetLiveBoard(view.Subject);
        if (liveBoard == null)
        {
            return;
        }

        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                var value = liveBoard[row, column];
                var image = view.Cells[row, column];
                var label = view.Labels[row, column];
                if (value >= 0)
                {
                    image.color = tileColors[value % tileColors.Length];
                    label.text = GetTileSymbol(value);
                }
                else
                {
                    image.color = new Color(0.20f, 0.22f, 0.27f, 0.45f);
                    label.text = string.Empty;
                }
            }
        }
    }

    private int[,] GetLiveBoard(string subject)
    {
        if (subject == "玩家")
        {
            return board;
        }

        for (var i = 0; i < competitors.Count; i++)
        {
            if (competitors[i].Config.Name == subject)
            {
                return competitors[i].Board;
            }
        }

        return null;
    }

    private void RenderReplayBoard(ReplayBoardView view)
    {
        var replayBoard = CopyBoard(initialBoardSnapshot);
        var records = GetMoveRecords(view.Subject);
        var states = GetBoardStateRecords(view.Subject);
        var currentRecords = new List<MoveRecord>();
        var removeCutoff = Mathf.Max(0f, replayTime - 0.24f);
        var atReplayEnd = replayTime >= replayDuration - 0.02f;
        for (var i = 0; i < states.Count; i++)
        {
            if (states[i].Time <= replayTime + 0.001f)
            {
                replayBoard = CopyBoard(states[i].BoardSnapshot);
            }
            else
            {
                break;
            }
        }

        var startIndex = 0;
        for (var i = 0; i < records.Count; i++)
        {
            var record = records[i];
            if (record.Time > replayTime + 0.001f)
            {
                break;
            }

            if (record.BoardSnapshot != null)
            {
                replayBoard = CopyBoard(record.BoardSnapshot);
                startIndex = i;
            }
        }

        for (var i = startIndex; i < records.Count; i++)
        {
            var record = records[i];
            if (record.Time > replayTime + 0.001f)
            {
                break;
            }

            if (atReplayEnd || record.Time <= removeCutoff)
            {
                ApplyRecordRemovalToBoard(replayBoard, record);
                continue;
            }

            currentRecords.Add(record);
        }

        for (var row = 1; row <= rows; row++)
        {
            for (var column = 1; column <= columns; column++)
            {
                var value = replayBoard[row, column];
                var image = view.Cells[row, column];
                var label = view.Labels[row, column];
                if (value >= 0)
                {
                    var color = tileColors[value % tileColors.Length];
                    var isCurrent = false;
                    for (var i = 0; i < currentRecords.Count; i++)
                    {
                        var currentRecord = currentRecords[i];
                        if ((currentRecord.FirstRow == row && currentRecord.FirstColumn == column) ||
                            (currentRecord.SecondRow == row && currentRecord.SecondColumn == column))
                        {
                            isCurrent = true;
                            break;
                        }
                    }

                    image.color = isCurrent ? Color.Lerp(color, Color.white, 0.35f) : color;
                    label.text = GetTileSymbol(value);
                }
                else
                {
                    image.color = new Color(0.20f, 0.22f, 0.27f, 0.45f);
                    label.text = string.Empty;
                }
            }
        }
    }

    private void ApplyReplayVisualBoard()
    {
        if (!replayActive || replaySubjects.Count == 0)
        {
            return;
        }

        var records = GetMoveRecords(replaySubjects[0]);
        RestoreBoardFromSnapshot();

        MoveRecord currentRecord = default;
        List<Vector2Int> currentPath = null;
        var hasCurrentRecord = false;
        var removeCutoff = Mathf.Max(0f, replayTime - 0.24f);

        for (var i = 0; i < records.Count; i++)
        {
            var record = records[i];
            if (record.Time <= removeCutoff)
            {
                ApplyRecordRemoval(record);
                continue;
            }

            if (record.Time <= replayTime)
            {
                currentRecord = record;
                currentPath = FindPath(record.FirstRow, record.FirstColumn, record.SecondRow, record.SecondColumn);
                hasCurrentRecord = true;
            }

            break;
        }

        RefreshTileViews();
        if (hasCurrentRecord)
        {
            var first = tiles[currentRecord.FirstRow, currentRecord.FirstColumn];
            var second = tiles[currentRecord.SecondRow, currentRecord.SecondColumn];
            if (first != null && second != null)
            {
                first.SetSelected(true);
                second.SetSelected(true);
            }

            if (currentPath != null)
            {
                ShowPath(currentPath, false, 0f);
            }
            else
            {
                ClearPath();
            }
        }
    }

    private List<MoveRecord> GetMoveRecords(string subject)
    {
        if (subject == "玩家")
        {
            return playerMoves;
        }

        for (var i = 0; i < competitors.Count; i++)
        {
            if (competitors[i].Config.Name == subject)
            {
                return competitors[i].Records;
            }
        }

        return playerMoves;
    }

    private List<BoardStateRecord> GetBoardStateRecords(string subject)
    {
        if (subject == "玩家")
        {
            return playerBoardStates;
        }

        for (var i = 0; i < competitors.Count; i++)
        {
            if (competitors[i].Config.Name == subject)
            {
                return competitors[i].BoardStates;
            }
        }

        return playerBoardStates;
    }

    private void ApplyRecordRemoval(MoveRecord record)
    {
        ApplyRecordRemovalToBoard(board, record);
    }

    private void ApplyRecordRemovalToBoard(int[,] targetBoard, MoveRecord record)
    {
        if (targetBoard == null)
        {
            return;
        }

        if (record.FirstRow >= 0 && record.FirstRow < rows + 2 && record.FirstColumn >= 0 && record.FirstColumn < columns + 2)
        {
            targetBoard[record.FirstRow, record.FirstColumn] = -1;
        }

        if (record.SecondRow >= 0 && record.SecondRow < rows + 2 && record.SecondColumn >= 0 && record.SecondColumn < columns + 2)
        {
            targetBoard[record.SecondRow, record.SecondColumn] = -1;
        }
    }

    private float GetReplayDuration()
    {
        var duration = Mathf.Max(playerFinishTime, 1f);
        for (var i = 0; i < competitors.Count; i++)
        {
            duration = Mathf.Max(duration, competitors[i].FinishTime);
        }

        return duration;
    }

    private string GetTimelineStatus(string subject, int second)
    {
        var events = GetTimelineEvents(subject);
        TimelineEvent? latest = null;
        var targetTime = second + 0.999f;

        for (var i = 0; i < events.Count; i++)
        {
            if (events[i].Time <= targetTime)
            {
                latest = events[i];
            }
            else
            {
                break;
            }
        }

        if (latest == null)
        {
            return "思考中，尚未产生操作";
        }

        var current = latest.Value;
        return current.State + " - " + current.Detail;
    }

    private List<TimelineEvent> GetTimelineEvents(string subject)
    {
        if (subject == "玩家")
        {
            return playerTimeline;
        }

        for (var i = 0; i < competitors.Count; i++)
        {
            if (competitors[i].Config.Name == subject)
            {
                return competitors[i].Timeline;
            }
        }

        return playerTimeline;
    }

    private void RecordPlayerEvent(string state, string detail)
    {
        playerTimeline.Add(new TimelineEvent("玩家", ElapsedGameTime(), state, detail));
    }

    private void RecordAiEvent(AiCompetitor competitor, string state, string detail)
    {
        competitor.Timeline.Add(new TimelineEvent(competitor.Config.Name, ElapsedGameTime(), state, detail));
    }

    private string FormatTime(float seconds)
    {
        return seconds.ToString("0.0") + "秒";
    }

    private static string GetTileSymbol(int value)
    {
        if (value < 26)
        {
            return ((char)('A' + value)).ToString();
        }

        return ((value - 26) % 10).ToString();
    }

    private void SetStatus(string message)
    {
        statusText.text = message;
    }

    private void ShuffleList<T>(List<T> values)
    {
        for (var i = values.Count - 1; i > 0; i--)
        {
            var swapIndex = Random.Range(0, i + 1);
            var temp = values[i];
            values[i] = values[swapIndex];
            values[swapIndex] = temp;
        }
    }

    private static void CreateEventSystemIfNeeded()
    {
        if (FindObjectOfType<EventSystem>() != null)
        {
            return;
        }

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        DontDestroyOnLoad(eventSystem);
    }

    private void InitializeAudio()
    {
        if (FindObjectsOfType<AudioListener>().Length == 0)
        {
            gameObject.AddComponent<AudioListener>();
        }

        uiAudioSource = gameObject.AddComponent<AudioSource>();
        uiAudioSource.playOnAwake = false;
        gameAudioSource = gameObject.AddComponent<AudioSource>();
        gameAudioSource.playOnAwake = false;
        ApplySoundVolume();

        uiClickClip = LoadSfx("ui_click");
        tileSelectClip = LoadSfx("tile_select");
        hintClip = LoadSfx("hint");
        shuffleClip = LoadSfx("shuffle");
        victoryClip = LoadSfx("victory");
        panelOpenClip = LoadSfx("panel_open");
        panelCloseClip = LoadSfx("panel_close");
        toggleClip = LoadSfx("toggle");
        confirmClip = LoadSfx("confirm");
        backClip = LoadSfx("back");
        autoSolveClip = LoadSfx("auto_solve");
        matchSuccessClips = new[] { LoadSfx("match_success_01"), LoadSfx("match_success_02"), LoadSfx("match_success_03") };
        matchErrorClips = new[] { LoadSfx("match_error_01"), LoadSfx("match_error_02"), LoadSfx("match_error_03"), LoadSfx("match_error_04") };
    }

    private void ApplySoundVolume()
    {
        var volume = Mathf.Clamp01(soundVolumePercent / 100f);
        if (uiAudioSource != null)
        {
            uiAudioSource.volume = 0.45f * volume;
        }

        if (gameAudioSource != null)
        {
            gameAudioSource.volume = 0.55f * volume;
        }
    }

    private AudioClip LoadSfx(string clipName)
    {
        return Resources.Load<AudioClip>("Audio/SFX/" + clipName);
    }

    private void PlayUiSound(AudioClip clip)
    {
        PlaySound(uiAudioSource, clip);
    }

    private void PlayGameSound(AudioClip clip)
    {
        PlaySound(gameAudioSource, clip);
    }

    private void PlayMatchSuccessSound()
    {
        if (matchSuccessClips == null || matchSuccessClips.Length == 0)
        {
            return;
        }

        PlayGameSound(matchSuccessClips[Random.Range(0, matchSuccessClips.Length)]);
    }

    private void PlayMatchErrorSound()
    {
        if (matchErrorClips == null || matchErrorClips.Length == 0)
        {
            return;
        }

        PlayGameSound(matchErrorClips[Random.Range(0, matchErrorClips.Length)]);
    }

    private void PlaySound(AudioSource source, AudioClip clip)
    {
        if (!soundEnabled || source == null || clip == null)
        {
            return;
        }

        source.PlayOneShot(clip);
    }

    private static Image CreatePanel(string name, Transform parent, Color color)
    {
        var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        var image = panel.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static RectTransform CreateSettingsSection(Transform parent, string title)
    {
        var section = CreatePanel("Settings Section " + title, parent, new Color(0.12f, 0.14f, 0.18f, 0.92f)).rectTransform;
        section.sizeDelta = new Vector2(0, 94);
        section.gameObject.AddComponent<LayoutElement>().preferredHeight = 94;

        var layout = section.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 8, 10);
        layout.spacing = 8;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var label = CreateText("Settings Section Title", section, title, 18, FontStyle.Bold, new Color(0.92f, 0.95f, 1f));
        label.alignment = TextAnchor.MiddleLeft;
        label.rectTransform.sizeDelta = new Vector2(0, 26);

        var grid = new GameObject("Settings Section Buttons", typeof(RectTransform), typeof(GridLayoutGroup)).GetComponent<RectTransform>();
        grid.SetParent(section, false);
        grid.sizeDelta = new Vector2(0, 36);
        grid.gameObject.AddComponent<LayoutElement>().preferredHeight = 36;

        var gridLayout = grid.GetComponent<GridLayoutGroup>();
        gridLayout.cellSize = new Vector2(128, 36);
        gridLayout.spacing = new Vector2(10, 10);
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = 4;
        return grid;
    }

    private static void FitSettingsSection(RectTransform grid)
    {
        var gridLayout = grid.GetComponent<GridLayoutGroup>();
        var columns = Mathf.Max(1, gridLayout.constraintCount);
        var rowsCount = Mathf.CeilToInt(grid.childCount / (float)columns);
        var gridHeight = rowsCount * gridLayout.cellSize.y + Mathf.Max(0, rowsCount - 1) * gridLayout.spacing.y + gridLayout.padding.vertical;
        grid.sizeDelta = new Vector2(0, gridHeight);
        grid.GetComponent<LayoutElement>().preferredHeight = gridHeight;

        var section = grid.parent as RectTransform;
        if (section != null)
        {
            var sectionLayout = section.GetComponent<VerticalLayoutGroup>();
            var sectionHeight = sectionLayout.padding.vertical + 26f + sectionLayout.spacing + gridHeight;
            section.sizeDelta = new Vector2(0, sectionHeight);
            section.GetComponent<LayoutElement>().preferredHeight = sectionHeight;
        }
    }

    private static void FitSettingsContent(RectTransform content)
    {
        var layout = content.GetComponent<VerticalLayoutGroup>();
        var height = (float)layout.padding.vertical;
        for (var i = 0; i < content.childCount; i++)
        {
            var child = content.GetChild(i) as RectTransform;
            if (child != null)
            {
                height += child.sizeDelta.y;
            }
        }

        height += Mathf.Max(0, content.childCount - 1) * layout.spacing;
        content.sizeDelta = new Vector2(0, height);
    }

    private static Scrollbar CreateVerticalScrollbar(string name, Transform parent)
    {
        var scrollbarObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Scrollbar));
        scrollbarObject.transform.SetParent(parent, false);
        var rect = scrollbarObject.GetComponent<RectTransform>();
        SetAnchor(rect, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f));
        rect.anchoredPosition = new Vector2(-4, 0);
        rect.sizeDelta = new Vector2(18, 0);
        scrollbarObject.GetComponent<Image>().color = new Color(0.06f, 0.08f, 0.11f, 0.75f);

        var handleObject = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handleObject.transform.SetParent(scrollbarObject.transform, false);
        var handleRect = handleObject.GetComponent<RectTransform>();
        Stretch(handleRect);
        handleRect.offsetMin = new Vector2(3, 3);
        handleRect.offsetMax = new Vector2(-3, -3);
        handleObject.GetComponent<Image>().color = new Color(0.45f, 0.58f, 0.72f, 0.95f);

        var scrollbar = scrollbarObject.GetComponent<Scrollbar>();
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scrollbar.targetGraphic = handleObject.GetComponent<Image>();
        scrollbar.handleRect = handleRect;
        return scrollbar;
    }

    private static Button CreateButton(string name, Transform parent, string label, Color color)
    {
        var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        var rect = buttonObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(110, 34);

        var image = buttonObject.GetComponent<Image>();
        image.color = color;

        var button = buttonObject.GetComponent<Button>();
        var colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
        colors.disabledColor = new Color(0.28f, 0.29f, 0.32f, 0.6f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;

        var text = CreateText("Label", buttonObject.transform, label, 17, FontStyle.Bold, Color.white);
        Stretch(text.rectTransform);
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 10;
        text.resizeTextMaxSize = 17;
        return button;
    }

    private static void SetButtonLabel(Button button, string label)
    {
        if (button == null)
        {
            return;
        }

        var text = button.GetComponentInChildren<Text>();
        if (text != null)
        {
            text.text = label;
        }
    }

    private static Text CreateText(string name, Transform parent, string text, int size, FontStyle style, Color color)
    {
        var textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);

        var textComponent = textObject.GetComponent<Text>();
        textComponent.text = text;
        textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComponent.fontSize = size;
        textComponent.fontStyle = style;
        textComponent.alignment = TextAnchor.MiddleCenter;
        textComponent.color = color;
        textComponent.raycastTarget = false;

        return textComponent;
    }

    private static void Stretch(RectTransform rectTransform)
    {
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    private static void SetAnchor(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
    {
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.pivot = pivot;
    }

    private struct MoveOption
    {
        public readonly Vector2Int First;
        public readonly Vector2Int Second;
        public readonly List<Vector2Int> Path;

        public MoveOption(Vector2Int first, Vector2Int second, List<Vector2Int> path)
        {
            First = first;
            Second = second;
            Path = path;
        }
    }

    private struct TimelineEvent
    {
        public readonly string Owner;
        public readonly float Time;
        public readonly string State;
        public readonly string Detail;

        public TimelineEvent(string owner, float time, string state, string detail)
        {
            Owner = owner;
            Time = time;
            State = state;
            Detail = detail;
        }
    }

    private struct MoveRecord
    {
        public readonly string Owner;
        public readonly int FirstRow;
        public readonly int FirstColumn;
        public readonly int SecondRow;
        public readonly int SecondColumn;
        public readonly int PathDistance;
        public readonly int ScoreGain;
        public readonly float Time;
        public readonly int[,] BoardSnapshot;

        public MoveRecord(string owner, int firstRow, int firstColumn, int secondRow, int secondColumn, int pathDistance, int scoreGain, float time, int[,] boardSnapshot = null)
        {
            Owner = owner;
            FirstRow = firstRow;
            FirstColumn = firstColumn;
            SecondRow = secondRow;
            SecondColumn = secondColumn;
            PathDistance = pathDistance;
            ScoreGain = scoreGain;
            Time = time;
            BoardSnapshot = boardSnapshot;
        }
    }

    private struct BoardStateRecord
    {
        public readonly float Time;
        public readonly int[,] BoardSnapshot;

        public BoardStateRecord(float time, int[,] boardSnapshot)
        {
            Time = time;
            BoardSnapshot = boardSnapshot;
        }
    }

    private struct AiConfig
    {
        public readonly string Name;
        public readonly float Delay;
        public readonly int Style;

        public AiConfig(string name, float delay, int style)
        {
            Name = name;
            Delay = delay;
            Style = style;
        }
    }

    private sealed class ReplayBoardView
    {
        public readonly string Subject;
        public readonly RectTransform Root;
        public readonly RectTransform Grid;
        public readonly GridLayoutGroup GridLayout;
        public readonly Image[,] Cells;
        public readonly Text[,] Labels;

        public ReplayBoardView(string subject, RectTransform root, RectTransform grid, GridLayoutGroup gridLayout, Image[,] cells, Text[,] labels)
        {
            Subject = subject;
            Root = root;
            Grid = grid;
            GridLayout = gridLayout;
            Cells = cells;
            Labels = labels;
        }
    }

    private sealed class AiCompetitor
    {
        public readonly AiConfig Config;
        public readonly int[,] Board;
        public readonly List<MoveRecord> Records = new List<MoveRecord>();
        public readonly List<BoardStateRecord> BoardStates = new List<BoardStateRecord>();
        public readonly List<TimelineEvent> Timeline = new List<TimelineEvent>();
        public int Moves;
        public int Score;
        public int Combo;
        public float LastMatchTime;
        public int PathDistanceTotal;
        public int AutoRefreshes;
        public bool Finished;
        public float FinishTime;

        public AiCompetitor(AiConfig config, int[,] board)
        {
            Config = config;
            Board = board;
        }
    }

    private struct ResultEntry
    {
        public readonly string Name;
        public readonly int Score;
        public readonly int AdjustedScore;
        public readonly string AdjustmentLabel;
        public readonly int Moves;
        public readonly float Time;
        public readonly int PairCount;
        public readonly int PathDistanceTotal;
        public readonly int AutoRefreshes;

        public ResultEntry(string name, int score, int moves, float time, int pairCount, int pathDistanceTotal, int autoRefreshes, int adjustedScore = -1, string adjustmentLabel = "")
        {
            Name = name;
            Score = score;
            AdjustedScore = adjustedScore < 0 ? score : adjustedScore;
            AdjustmentLabel = adjustmentLabel;
            Moves = moves;
            Time = Mathf.Max(0.01f, time);
            PairCount = Mathf.Max(1, pairCount);
            PathDistanceTotal = pathDistanceTotal;
            AutoRefreshes = autoRefreshes;
        }

        public float AverageSpeed
        {
            get { return PairCount / Time; }
        }

        public float AveragePath
        {
            get { return (float)PathDistanceTotal / PairCount; }
        }

        public ResultEntry WithAdjustedScore(int adjustedScore, string adjustmentLabel)
        {
            return new ResultEntry(Name, Score, Moves, Time, PairCount, PathDistanceTotal, AutoRefreshes, adjustedScore, adjustmentLabel);
        }

        public float CombinedScore
        {
            get
            {
                var speedScore = AverageSpeed * 900f;
                var pathQualityScore = Mathf.Max(0f, 180f - AveragePath * 10f);
                return AdjustedScore + speedScore + pathQualityScore - AutoRefreshes * 20f;
            }
        }
    }

    private sealed class TileView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private LinkLinkGame game;
        private Button button;
        private Image image;
        private Text label;
        private Color normalColor;
        private bool selected;
        private bool hovered;
        private bool predicted;
        private float targetScale = 1f;

        public int Row { get; private set; }
        public int Column { get; private set; }
        public Color LastColor { get; private set; }

        public void Setup(LinkLinkGame owner, int row, int column, Button tileButton)
        {
            game = owner;
            Row = row;
            Column = column;
            button = tileButton;
            image = GetComponent<Image>();
            label = GetComponentInChildren<Text>();
            button.onClick.AddListener(() => game.SelectTile(this));
        }

        public void SetValue(int value, Color color)
        {
            selected = false;
            hovered = false;
            predicted = false;
            targetScale = 1f;
            normalColor = color;
            LastColor = color;
            image.color = normalColor;
            label.text = GetTileSymbol(value);
            label.color = Color.white;
            button.interactable = true;
            gameObject.SetActive(true);
            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            this.selected = selected;
            RefreshVisualTarget();
        }

        public void SetPredicted(bool isPredicted)
        {
            predicted = isPredicted;
            RefreshVisualTarget();
        }

        public void Pulse()
        {
            SetSelected(true);
            game.StartCoroutine(StopPulse());
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            RefreshVisualTarget();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            RefreshVisualTarget();
        }

        public void Clear()
        {
            button.interactable = false;
            selected = false;
            hovered = false;
            predicted = false;
            label.text = string.Empty;
            image.color = new Color(0.10f, 0.12f, 0.15f, 0.28f);
            targetScale = 1f;
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, Time.unscaledDeltaTime * 14f);
        }

        private void RefreshVisualTarget()
        {
            if (!button.interactable)
            {
                return;
            }

            targetScale = selected ? 1.12f : hovered ? 1.08f : predicted ? 1.04f : 1f;
            var tint = selected ? 0.38f : hovered ? 0.24f : predicted ? 0.14f : 0f;
            image.color = Color.Lerp(normalColor, Color.white, tint);
        }

        private IEnumerator StopPulse()
        {
            yield return new WaitForSeconds(2.2f);
            if (button.interactable)
            {
                SetSelected(false);
            }
        }
    }
}
