
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StealthCooldownUI : MonoBehaviour
{
    [Header("UI References")]
    public Image cooldownOverlay;
    public TMP_Text cooldownText;

    [SerializeField] private PlayerController player;

    void LateUpdate()
    {
        float remaining = player != null ? player.StealthCooldownRemaining : 0f;
        bool isCoolingDown = remaining > 0f;

        if (cooldownOverlay != null)
        {
            cooldownOverlay.enabled = isCoolingDown;
            cooldownOverlay.fillAmount = isCoolingDown
                ? Mathf.Clamp01(remaining / Mathf.Max(player.stealthCooldown, 0.01f))
                : 0f;
        }

        if (cooldownText != null)
        {
            cooldownText.gameObject.SetActive(isCoolingDown);
            if (isCoolingDown)
                cooldownText.text = Mathf.CeilToInt(remaining).ToString();
        }
    }
}
