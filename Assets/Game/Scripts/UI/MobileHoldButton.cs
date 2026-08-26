using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MobileHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionType { MoveLeft, MoveRight, Jump, Interact }
    [SerializeField] private ActionType action;
    private PlayerController2D player;
    private Image image;
    private Sprite normalSprite;
    private Sprite pressedSprite;

    public void Configure(ActionType type)
    {
        action = type;
    }

    public void ConfigureVisual(Sprite normal, Sprite pressed)
    {
        normalSprite = normal;
        pressedSprite = pressed;
        if (image == null) image = GetComponent<Image>();
        if (image != null && normalSprite != null) image.sprite = normalSprite;
    }

    void Awake() => FindPlayer();

    void FindPlayer()
    {
        if (player == null) player = FindFirstObjectByType<PlayerController2D>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetPressed(true);
        FindPlayer();
        if (player == null) return;
        if (action == ActionType.Jump) player.PressMobileJump();
        else if (action == ActionType.Interact) player.PressMobileInteract();
        else player.SetMobileMove(action == ActionType.MoveLeft ? -1f : 1f);
    }

    public void OnPointerUp(PointerEventData eventData) => ReleaseMove();
    public void OnPointerExit(PointerEventData eventData) => ReleaseMove();

    void ReleaseMove()
    {
        SetPressed(false);
        if (action != ActionType.Jump && action != ActionType.Interact && player != null) player.SetMobileMove(0f);
    }

    private void SetPressed(bool pressed)
    {
        if (image == null) image = GetComponent<Image>();
        if (image == null) return;
        if (pressedSprite != null && normalSprite != null)
            image.sprite = pressed ? pressedSprite : normalSprite;
    }
}
