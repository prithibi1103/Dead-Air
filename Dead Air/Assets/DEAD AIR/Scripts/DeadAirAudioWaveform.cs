
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class DeadAirAudioWaveform : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Appearance")]
    public Color waveformColor = new Color(0.9f, 0.22f, 0.27f, 1f);

    [Header("Signal Settings")]
    public float sensitivity = 18f;
    public float waveformHeight = 0.45f;
    public float refreshRate = 30f;

    [Header("Horror Effects")]
    [Range(0f, 1f)]
    public float glitchChance = 0.08f;

    private const int Width = 640;
    private const int Height = 360;

    private Texture2D screen;
    private Color32[] pixels;
    private Color32[] background;
    private float[] samples = new float[1024];

    private float nextRefresh;

    void Start()
    {
        screen = new Texture2D(
            Width, Height, TextureFormat.RGBA32, false);

        screen.filterMode = FilterMode.Bilinear;
        screen.wrapMode = TextureWrapMode.Clamp;

        pixels = new Color32[Width * Height];
        background = new Color32[Width * Height];

        RawImage display = GetComponent<RawImage>();

        display.texture = screen;
        display.color = Color.white;
        display.raycastTarget = false;

        CreateBackground();
        RenderSignal();
    }

    void Update()
    {
        if (Time.unscaledTime < nextRefresh)
            return;

        nextRefresh = Time.unscaledTime +
            1f / Mathf.Max(1f, refreshRate);

        RenderSignal();
    }

    void CreateBackground()
    {
        for (int i = 0; i < background.Length; i++)
        {
            background[i] = new Color32(0, 0, 0, 0);
        }
    }

    void RenderSignal()
    {
        System.Array.Copy(background, pixels, pixels.Length);
        System.Array.Clear(samples, 0, samples.Length);

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.GetOutputData(samples, 0);
        }

        int previousY = Height / 2;

        for (int x = 0; x < Width; x++)
        {
            int index = x * (samples.Length - 1) / (Width - 1);

            float signal = samples[index] * sensitivity;
            signal = Mathf.Clamp(signal, -1f, 1f);

            int y = Mathf.RoundToInt(
                Height * 0.5f +
                signal * Height * waveformHeight);

            y = Mathf.Clamp(y, 5, Height - 6);

            if (x == 0)
                previousY = y;

            for (int p = Mathf.Min(previousY, y);
                 p <= Mathf.Max(previousY, y); p++)
            {
                for (int glow = -4; glow <= 4; glow++)
                {
                    float strength =
                        (1f - Mathf.Abs(glow) / 5f) * 0.15f;

                    Color glowColor = waveformColor;
                    glowColor.a *= strength;

                    AddPixel(x, p + glow, glowColor);
                }

                AddPixel(x, p, waveformColor);
            }

            previousY = y;
        }

        if (Random.value < glitchChance)
        {
            int glitchY = Random.Range(0, Height - 4);

            for (int y = glitchY; y < glitchY + 3; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Color glitchColor = waveformColor;
                    glitchColor.a *= Random.Range(0.02f, 0.15f);

                    AddPixel(x, y, glitchColor);
                }
            }
        }

        screen.SetPixels32(pixels);
        screen.Apply(false);
    }

    void AddPixel(int x, int y, Color color)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return;

        int index = y * Width + x;

        Color existing = pixels[index];

        float alpha = Mathf.Clamp01(color.a);

        float outputAlpha =
            alpha + existing.a * (1f - alpha);

        if (outputAlpha <= 0f)
            return;

        Color result = new Color(
            (color.r * alpha +
             existing.r * existing.a * (1f - alpha)) / outputAlpha,

            (color.g * alpha +
             existing.g * existing.a * (1f - alpha)) / outputAlpha,

            (color.b * alpha +
             existing.b * existing.a * (1f - alpha)) / outputAlpha,

            outputAlpha
        );

        pixels[index] = result;
    }

    void OnDestroy()
    {
        if (screen != null)
            Destroy(screen);
    }
}
