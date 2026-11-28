
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NoiseLevelUI : MonoBehaviour
{
    [Header("UI References")]
    public Slider noiseSlider;
    public TMP_Text noiseText;

    [SerializeField] private PlayerController player;

    public float noiseLevel => player != null ? Mathf.Clamp01(player.NoiseLevel) * 100f : 0f;

    void LateUpdate()
    {
        float noiseLevel = this.noiseLevel;

        if (noiseSlider != null)
        {
            noiseSlider.value = noiseLevel;

            Image fillImage = noiseSlider.fillRect != null
                ? noiseSlider.fillRect.GetComponent<Image>()
                : null;

            if (fillImage != null)
            {
                if (noiseLevel <= 10f)
                    fillImage.color = Color.green;
                else if (noiseLevel <= 40f)
                    fillImage.color = Color.yellow;
                else
                    fillImage.color = Color.red;
            }
        }

        if (noiseText != null)
        {
            noiseText.text =
                "Noise Level: " +
                Mathf.RoundToInt(noiseLevel) + "%";
        }
    }
}
