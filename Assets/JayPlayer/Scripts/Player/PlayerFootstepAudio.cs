
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerFootstepAudio : MonoBehaviour
{
    [Header("References")]
    public AudioClip footstepClip;

    [Header("Footstep Volume")]
    [Range(0f, 1f)]
    public float walkVolume = 0.5f;

    [Range(0f, 1f)]
    public float sprintVolume = 1f;

    [Range(0f, 1f)]
    public float stealthVolume = 0.1f;

    private AudioSource audioSource;
    private PlayerController player;

    void Awake()
    {
        // Get components from Player
        audioSource = GetComponent<AudioSource>();
        player = GetComponent<PlayerController>();
    }

    void OnEnable()
    {
        // Listen to footstep events
        PlayerController.NoiseGenerated += PlayFootstep;
    }

    void OnDisable()
    {
        // Stop listening when disabled
        PlayerController.NoiseGenerated -= PlayFootstep;
    }

    void PlayFootstep(Vector3 position, float noiseRadius)
    {
        if (player == null || footstepClip == null)
            return;

        // Only play footsteps belonging to this Player
        if (Vector3.Distance(position, transform.position) > 0.1f)
            return;

        // Default walking volume
        float currentVolume = walkVolume;

        // Sprint footsteps
        if (player.IsSprinting)
        {
            currentVolume = sprintVolume;
        }
        // Stealth footsteps
        else if (player.IsStealthing)
        {
            currentVolume = stealthVolume;
        }

        // Play a single footstep sound
        audioSource.PlayOneShot(footstepClip, currentVolume);
    }
}
