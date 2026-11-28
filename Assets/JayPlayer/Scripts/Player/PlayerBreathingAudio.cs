using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class PlayerBreathingAudio : MonoBehaviour
{
    private PlayerController player;
    private AudioSource breathing;
    private bool wasSprinting;

    private void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        breathing = GetComponent<AudioSource>();
    }

    private void LateUpdate()
    {
        if (player == null || !player.isActiveAndEnabled)
        {
            wasSprinting = false;
            return;
        }

        if (Time.timeScale == 0f)
            return;

        if (player.IsSprinting)
        {
            wasSprinting = true;
            return;
        }

        if (!wasSprinting)
            return;

        wasSprinting = false;
        if (breathing.clip != null)
            breathing.Play();
    }

    private void OnDisable()
    {
        wasSprinting = false;
    }
}
