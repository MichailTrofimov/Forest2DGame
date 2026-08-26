using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ElderDialogue : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 2.2f;
    [SerializeField] private Vector2 promptOffset = new Vector2(0f, 1.8f);
    [SerializeField] private Vector2 bubbleOffset = new Vector2(0f, 2.65f);
    [SerializeField] private float talkSoundDuration = 2.6f;
    [SerializeField] private float talkSoundInterval = 0.16f;
    [SerializeField] private string promptText = "Нажмите E";
    [SerializeField] private string dialogueText =
        "Твоего друга захватил злой монстр!\nЧтобы освободить его, собери минимум 500 монет.\nПоспеши, юная героиня!";

    private Transform player;
    private PlayerController2D playerController;
    private Camera mainCamera;
    private bool dialogueVisible;
    private float talkSoundTimer;
    private float talkSoundRemaining;
    private Font browserFont;

    private void Awake()
    {
        mainCamera = Camera.main;
        RefreshLocalizedText();
    }

    private void OnEnable()
    {
        GameLocalization.Changed += RefreshLocalizedText;
    }

    private void OnDisable()
    {
        GameLocalization.Changed -= RefreshLocalizedText;
    }

    private void Update()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
                playerObject = GameObject.Find("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
                playerController = playerObject.GetComponent<PlayerController2D>();
            }
        }
        else if (playerController == null)
        {
            playerController = player.GetComponent<PlayerController2D>();
        }

        if (!IsPlayerNear())
        {
            dialogueVisible = false;
            talkSoundRemaining = 0f;
            return;
        }

        // On mobile the E key is represented by the shared interaction button.
        // Keep the physical E/backquote keys for desktop and Russian layouts.
        bool mobileInteract = playerController != null && playerController.ConsumeMobileInteract();
        bool keyboardInteract = Keyboard.current != null &&
                                 (Keyboard.current.eKey.wasPressedThisFrame ||
                                  Keyboard.current.backquoteKey.wasPressedThisFrame);
        if (mobileInteract || keyboardInteract)
        {
            dialogueVisible = !dialogueVisible;
            if (dialogueVisible)
            {
                talkSoundRemaining = talkSoundDuration;
                talkSoundTimer = 0f;
            }
            else
            {
                talkSoundRemaining = 0f;
            }
        }

        if (dialogueVisible && talkSoundRemaining > 0f)
        {
            talkSoundRemaining -= Time.deltaTime;
            talkSoundTimer -= Time.deltaTime;

            if (talkSoundTimer <= 0f)
            {
                talkSoundTimer = talkSoundInterval;
                GameAudio.PlayElderTalk();
            }
        }
    }

    private void OnGUI()
    {
        if (browserFont == null)
            browserFont = Resources.Load<Font>("Fonts/Roboto-Regular");
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || !IsPlayerNear())
            return;

        if (!dialogueVisible)
        {
            DrawPrompt();
            return;
        }

        DrawDialogueBubble();
    }

    private bool IsPlayerNear()
    {
        return player != null && Vector2.Distance(player.position, transform.position) <= interactionDistance;
    }

    private void DrawPrompt()
    {
        Vector2 screen = WorldToGuiPoint((Vector2)transform.position + promptOffset);
        float scale = Mathf.Clamp(Screen.height / 720f, 0.75f, 1.35f);
        float width = 210f * scale;
        float height = 48f * scale;

        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(20f * scale),
            fontStyle = FontStyle.Bold
        };
        style.font = browserFont;
        style.normal.textColor = Color.white;

        GUI.Box(new Rect(screen.x - width * 0.5f, screen.y - height * 0.5f, width, height), promptText, style);
    }

    private void DrawDialogueBubble()
    {
        Vector2 screen = WorldToGuiPoint((Vector2)transform.position + bubbleOffset);
        float scale = Mathf.Clamp(Screen.height / 720f, 0.75f, 1.35f);
        float width = Mathf.Min(560f * scale, Screen.width - 40f);

        GUIStyle bubble = new GUIStyle(GUI.skin.box)
        {
            padding = new RectOffset(24, 24, 22, 22),
            fontSize = Mathf.RoundToInt(22f * scale),
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            alignment = TextAnchor.MiddleLeft
        };
        bubble.font = browserFont;
        bubble.normal.textColor = Color.white;

        float contentWidth = width - 48f;
        float contentHeight = bubble.CalcHeight(new GUIContent(dialogueText), contentWidth);
        float height = Mathf.Max(168f * scale, contentHeight + 28f * scale);

        Rect rect = new Rect(
            Mathf.Clamp(screen.x - width * 0.5f, 20f, Screen.width - width - 20f),
            Mathf.Clamp(screen.y - height, 20f, Screen.height - height - 20f),
            width,
            height);

        Color previous = GUI.color;
        GUI.color = Color.white;
        GUI.Box(rect, dialogueText, bubble);
        GUI.color = previous;
    }

    private void RefreshLocalizedText()
    {
        promptText = GameLocalization.T("ElderPrompt", "Нажмите E", "Press E");
        dialogueText = GameLocalization.T(
            "ElderDialogue",
            "Твоего друга захватил злой монстр!\nЧтобы освободить его, собери минимум 500 монет.\nПоспеши, юная героиня!",
            "Your friend was captured by an evil monster!\nTo free them, collect at least 500 coins.\nHurry, brave hero!");
    }

    private Vector2 WorldToGuiPoint(Vector2 world)
    {
        Vector3 screen = mainCamera.WorldToScreenPoint(world);
        return new Vector2(screen.x, Screen.height - screen.y);
    }
}
