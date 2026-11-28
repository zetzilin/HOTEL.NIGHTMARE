
using UnityEngine;

public class PlayerDebugUI : MonoBehaviour
{
    public PlayerController player;

    void Start()
    {
        // Get PlayerController from the same object
        if (player == null)
        {
            player = GetComponent<PlayerController>();
        }
    }

    void OnGUI()
    {
        if (player == null)
            return;

        // Background panel
        GUI.Box(
            new Rect(20, 20, 290, 180),
            "PLAYER DEBUG UI"
        );

        // Noise Level
        float noise = Mathf.Clamp01(player.NoiseLevel);

        GUI.Label(
            new Rect(35, 50, 250, 25),
            "Noise Level: " + (noise * 100f).ToString("F0") + "%"
        );

        // Noise bar background
        GUI.Box(new Rect(35, 80, 250, 18), "");

        // Noise bar fill
        Color originalColor = GUI.color;
        GUI.color = Color.yellow;

        if (noise > 0f)
        {
            GUI.DrawTexture(
                new Rect(37, 82, 246f * noise, 14),
                Texture2D.whiteTexture
            );
        }

        GUI.color = originalColor;

        // Sprint status
        string sprintStatus = "READY";

        if (player.IsSprinting)
        {
            sprintStatus = "ACTIVE";
        }
        else if (player.SprintCooldownRemaining > 0f)
        {
            sprintStatus = "CD: " +
                player.SprintCooldownRemaining.ToString("F1") + "s";
        }

        GUI.Label(
            new Rect(35, 115, 250, 25),
            "Sprint: " + sprintStatus
        );

        // Stealth status
        string stealthStatus = "READY";

        if (player.IsStealthing)
        {
            stealthStatus = "ACTIVE";
        }
        else if (player.StealthCooldownRemaining > 0f)
        {
            stealthStatus = "CD: " +
                player.StealthCooldownRemaining.ToString("F1") + "s";
        }

        GUI.Label(
            new Rect(35, 150, 250, 25),
            "Stealth: " + stealthStatus
        );
    }
}
