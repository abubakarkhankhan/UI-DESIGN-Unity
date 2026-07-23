using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Reusable UI button feedback effect for mobile menus.
/// Attach to any UI Button (or any GameObject with an Image component)
/// and assign the Normal and Pressed sprites in the Inspector.
///
/// Behaviour:
/// - Pointer enters / hovers over the button -> scales UP slightly (zoom in).
/// - Pointer is pressed down -> swaps to the Pressed sprite and scales DOWN
///   (below the base scale) for tactile press feedback.
/// - Pointer released or leaves the button -> smoothly returns to the
///   Normal sprite and original scale.
///
/// This script only handles visual feedback. It does not interfere with
/// the Button component's onClick event, so click logic (scene loading,
/// opening panels, etc.) can be wired up separately.
/// </summary>
[RequireComponent(typeof(Image))]
public class UIButtonPressEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerEnterHandler
{
    [Header("Sprite Swap")]
    [Tooltip("Sprite shown when the button is not being pressed.")]
    [SerializeField] private Sprite normalSprite;

    [Tooltip("Sprite shown while the button is being pressed.")]
    [SerializeField] private Sprite pressedSprite;

    [Header("Hover Zoom")]
    [Tooltip("Scale multiplier applied while the pointer is hovering over the button (zoom in).")]
    [SerializeField, Range(1f, 1.5f)] private float hoverScaleMultiplier = 1.1f;

    [Header("Press Scale")]
    [Tooltip("Scale multiplier applied while the button is pressed (shrink).")]
    [SerializeField, Range(0.5f, 1f)] private float pressedScaleMultiplier = 0.95f;

    [Tooltip("How quickly the button animates between scales. 0 = instant.")]
    [SerializeField, Min(0f)] private float scaleAnimationSpeed = 18f;

    // Cached references
    private Image targetImage;
    private RectTransform targetRectTransform;

    // Cached original state
    private Vector3 originalScale;
    private Vector3 hoverScale;
    private Vector3 pressedScale;

    // Current animation target scale
    private Vector3 desiredScale;

    private bool isPointerOver;
    private bool isPressed;

    private void Awake()
    {
        targetImage = GetComponent<Image>();
        targetRectTransform = GetComponent<RectTransform>();

        originalScale = targetRectTransform.localScale;
        hoverScale = originalScale * hoverScaleMultiplier;
        pressedScale = originalScale * pressedScaleMultiplier;
        desiredScale = originalScale;

        if (normalSprite != null)
        {
            targetImage.sprite = normalSprite;
        }
    }

    private void Update()
    {
        if (scaleAnimationSpeed <= 0f)
        {
            targetRectTransform.localScale = desiredScale;
            return;
        }

        targetRectTransform.localScale = Vector3.Lerp(
            targetRectTransform.localScale,
            desiredScale,
            Time.unscaledDeltaTime * scaleAnimationSpeed);
    }

    /// <summary>Pointer/touch enters the button bounds (hover zoom in).</summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
        RefreshVisualState();
    }

    /// <summary>Pointer/touch leaves the button bounds.</summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        isPressed = false;
        RefreshVisualState();
    }

    /// <summary>Pointer/touch presses down on the button.</summary>
    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        RefreshVisualState();
    }

    /// <summary>Pointer/touch is released over the button.</summary>
    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        RefreshVisualState();
    }

    /// <summary>
    /// Applies the correct sprite + target scale based on current pointer state.
    /// Priority: Pressed > Hovered > Normal.
    /// </summary>
    private void RefreshVisualState()
    {
        if (isPressed)
        {
            if (pressedSprite != null) targetImage.sprite = pressedSprite;
            desiredScale = pressedScale;
        }
        else if (isPointerOver)
        {
            if (normalSprite != null) targetImage.sprite = normalSprite;
            desiredScale = hoverScale;
        }
        else
        {
            if (normalSprite != null) targetImage.sprite = normalSprite;
            desiredScale = originalScale;
        }
    }
}
