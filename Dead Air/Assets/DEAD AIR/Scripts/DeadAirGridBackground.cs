using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class DeadAirGridBackground : MonoBehaviour
{
    public Color backgroundColor = new Color(0.01f, 0.01f, 0.01f, 1f);
    public Color gridColor = new Color(0.18f, 0.05f, 0.05f, 0.18f);

    public int textureWidth = 1280;
    public int textureHeight = 720;
    public int gridSpacing = 40;

    private Texture2D gridTexture;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        gridTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        gridTexture.filterMode = FilterMode.Bilinear;
        gridTexture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < textureHeight; y++)
        {
            for (int x = 0; x < textureWidth; x++)
            {
                Color color = backgroundColor;

                if (x % gridSpacing == 0 || y % gridSpacing == 0)
                {
                    color = gridColor;
                }

                float dx = (x - textureWidth * 0.5f) / textureWidth;
                float dy = (y - textureHeight * 0.5f) / textureHeight;
                float vignette = Mathf.Clamp01(1f - (dx * dx + dy * dy) * 2.2f);

                color *= vignette;
                color.a = Mathf.Max(color.a, backgroundColor.a);

                gridTexture.SetPixel(x, y, color);
            }
        }

        gridTexture.Apply();

        RawImage rawImage = GetComponent<RawImage>();
        rawImage.texture = gridTexture;
        rawImage.color = Color.white;
        rawImage.raycastTarget = false;
    }

    void OnDestroy()
    {
        if (gridTexture != null)
        {
            Destroy(gridTexture);
        }
    }
}