
using UnityEngine;
using UnityEngine.UI;

public class NoiseWaveformUI : MonoBehaviour
{
    [Header("Noise Reference")]
    public NoiseLevelUI noiseUI;

    [Header("Waveform Settings")]
    public int barCount = 21;
    public float barWidth = 5f;
    public float barSpacing = 4f;
    public float maxBarHeight = 38f;
    public float animationSpeed = 5f;

    [Header("Waveform Colors")]
    public Color quietColor = Color.green;
    public Color mediumColor = Color.yellow;
    public Color loudColor = Color.red;

    private RectTransform[] bars;
    private Image[] barImages;

    void Start()
    {
        CreateBars();
    }

    void CreateBars()
    {
        bars = new RectTransform[barCount];
        barImages = new Image[barCount];

        float totalWidth =
            barCount * barWidth +
            (barCount - 1) * barSpacing;

        for (int i = 0; i < barCount; i++)
        {
            GameObject bar = new GameObject(
                "WaveBar_" + i,
                typeof(RectTransform),
                typeof(Image)
            );

            bar.transform.SetParent(transform, false);

            RectTransform rect = bar.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            rect.sizeDelta = new Vector2(barWidth, 4f);

            float xPosition =
                -totalWidth / 2f +
                barWidth / 2f +
                i * (barWidth + barSpacing);

            rect.anchoredPosition = new Vector2(xPosition, 0f);

            bars[i] = rect;
            barImages[i] = bar.GetComponent<Image>();
            barImages[i].raycastTarget = false;
        }
    }

    void Update()
    {
        if (noiseUI == null || bars == null)
            return;

        float intensity = Mathf.Clamp01(
            noiseUI.noiseLevel / 100f
        );

        Color currentColor;

        if (intensity <= 0.1f)
            currentColor = quietColor;
        else if (intensity <= 0.4f)
            currentColor = mediumColor;
        else
            currentColor = loudColor;

        for (int i = 0; i < bars.Length; i++)
        {
            float wave = Mathf.PerlinNoise(
                Time.time * animationSpeed,
                i * 0.25f
            );

            float height = Mathf.Lerp(
                2f,
                4f + wave * maxBarHeight,
                intensity
            );

            bars[i].sizeDelta = new Vector2(
                barWidth,
                height
            );

            barImages[i].color = currentColor;
        }
    }
}
