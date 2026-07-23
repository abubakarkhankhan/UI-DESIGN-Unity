using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Reusable UI button sound effect script for mobile menus.
/// Attach to any UI Button (or any GameObject with a graphic that
/// receives pointer events) and assign a Hover Sound and a Click Sound
/// in the Inspector.
///
/// - Pointer enters the button (crosshair/cursor moves over it) -> plays Hover Sound.
/// - Pointer performs a full click on the button -> plays Click Sound.
///
/// Uses AudioSource.PlayOneShot so rapid hovers/clicks don't cut each other off,
/// and multiple buttons can share one AudioSource if desired.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("Clips")]
    [Tooltip("Sound played when the pointer/cursor moves over the button.")]
    [SerializeField] private AudioClip hoverSound;

    [Tooltip("Sound played when the button is clicked.")]
    [SerializeField] private AudioClip clickSound;

    [Header("Playback")]
    [Tooltip("AudioSource used to play the clips. Auto-assigned from this GameObject if left empty.")]
    [SerializeField] private AudioSource audioSource;

    [Range(0f, 1f)]
    [Tooltip("Volume for hover sound playback.")]
    [SerializeField] private float hoverVolume = 0.6f;

    [Range(0f, 1f)]
    [Tooltip("Volume for click sound playback.")]
    [SerializeField] private float clickVolume = 1f;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        // Make sure the AudioSource itself doesn't auto-play or loop on its own.
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    /// <summary>Pointer/cursor moves over the button.</summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        PlayClip(hoverSound, hoverVolume);
    }

    /// <summary>Button is clicked (full press + release over the same target).</summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        PlayClip(clickSound, clickVolume);
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip, volume);
    }
}
