using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class PlayerStealthBreathingAudio : MonoBehaviour
{
    [SerializeField] private AudioClip inhaleClip;
    [SerializeField] private AudioClip exhaleClip;

    private PlayerController player;
    private AudioSource breathing;
    private bool wasStealthing;

    private void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        breathing = GetComponent<AudioSource>();
    }

    private void LateUpdate()
    {
        if (player == null || !player.isActiveAndEnabled)
        {
            wasStealthing = false;
            return;
        }

        if (Time.timeScale == 0f)
            return;

        bool isStealthing = player.IsStealthing;
        if (isStealthing == wasStealthing)
            return;

        wasStealthing = isStealthing;
        AudioClip clip = isStealthing ? inhaleClip : exhaleClip;
        if (clip != null)
        {
            breathing.clip = clip;
            breathing.Play();
        }
    }

    private void OnDisable()
    {
        wasStealthing = false;
    }
}
