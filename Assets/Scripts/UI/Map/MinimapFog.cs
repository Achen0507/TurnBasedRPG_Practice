using UnityEngine;
using UnityEngine.UI;

public class MinimapFog : MonoBehaviour
{
    public RawImage minimapImage;
    public Texture2D fullMapTexture;     // 完整大地图
    public Camera playerCamera;
    public RectTransform textContainer;
    private GameObject player;

    [Header("地图边界设置")]
    public float worldMinX = -224.3f;
    public float worldMaxX = 375.7f;
    public float worldMinZ = -278.2f;
    public float worldMaxZ = 321.8f;

    [Header("显示设置")]
    public float minimapWorldSize = 200f;  
    public int textureSize = 256;          // 渲染出来的贴图分辨率

    [Header("迷雾设置")]
    public float exploreRadius = 15f;      // 探索半径
    public int fogResolution = 512;        

    private Texture2D minimapTexture;
    private Texture2D globalFogMask;      
    private Color[] fogPixels;
    private float lastUpdateTime;
    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    void Start()
    {
        if (fullMapTexture == null || player == null) return;

        minimapTexture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        minimapImage.texture = minimapTexture;

        globalFogMask = new Texture2D(fogResolution, fogResolution, TextureFormat.RGBA32, false);
        fogPixels = new Color[fogResolution * fogResolution];
        for (int i = 0; i < fogPixels.Length; i++)
            fogPixels[i] = Color.black;  // 黑色 = 未探索
        globalFogMask.SetPixels(fogPixels);
        globalFogMask.Apply();

        UpdateMinimap();
    }

    void Update()
    {
        if (Time.time - lastUpdateTime > 0.1f)
        {
            UpdateMinimap();
            lastUpdateTime = Time.time;
        }
        ExploreArea();

        if (playerCamera != null)
        {
            float angle = playerCamera.transform.eulerAngles.y;
            minimapImage.transform.rotation = Quaternion.Euler(0, 0, angle); 

            if (textContainer != null)
                textContainer.rotation = Quaternion.Euler(0, 0, -angle);
        }
        UpdateMinimap();
    }

    void ExploreArea()
    {
        float u = (player.transform.position.x - worldMinX) / (worldMaxX - worldMinX);
        float v = (player.transform.position.z - worldMinZ) / (worldMaxZ - worldMinZ);

        // 边界检查
        if (u < 0 || u > 1 || v < 0 || v > 1) return;

        int centerX = Mathf.RoundToInt(u * (fogResolution - 1));
        int centerZ = Mathf.RoundToInt(v * (fogResolution - 1));

        // 探索半径（像素）
        float worldWidth = worldMaxX - worldMinX;
        int radiusPixels = Mathf.CeilToInt(exploreRadius / worldWidth * fogResolution);
        if (radiusPixels < 1) radiusPixels = 1;

        bool changed = false;

        for (int x = -radiusPixels; x <= radiusPixels; x++)
        {
            for (int z = -radiusPixels; z <= radiusPixels; z++)
            {
                if (x * x + z * z <= radiusPixels * radiusPixels)
                {
                    int px = centerX + x;
                    int pz = centerZ + z;

                    if (px >= 0 && px < fogResolution && pz >= 0 && pz < fogResolution)
                    {
                        int idx = pz * fogResolution + px;
                        if (fogPixels[idx] != Color.white)
                        {
                            fogPixels[idx] = Color.white;
                            changed = true;
                        }
                    }
                }
            }
        }

        if (changed)
        {
            globalFogMask.SetPixels(fogPixels);
            globalFogMask.Apply();
           
        }
    }

    void UpdateMinimap()
    {
        float halfSize = minimapWorldSize / 2f;
        float currentMinX = player.transform.position.x - halfSize;
        float currentMinZ = player.transform.position.z - halfSize;

        Color[] displayPixels = new Color[textureSize * textureSize];

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float worldX = currentMinX + ((float)x / textureSize) * minimapWorldSize;
                float worldZ = currentMinZ + ((float)y / textureSize) * minimapWorldSize;

                float mapU = (worldX - worldMinX) / (worldMaxX - worldMinX);
                float mapV = (worldZ - worldMinZ) / (worldMaxZ - worldMinZ);

                if (mapU >= 0 && mapU <= 1 && mapV >= 0 && mapV <= 1)
                {
                    Color mapColor = fullMapTexture.GetPixelBilinear(mapU, mapV);
                    Color fogColor = globalFogMask.GetPixelBilinear(mapU, mapV);

                    if (fogColor.r > 0.5f)  // 白色代表已探索
                        displayPixels[y * textureSize + x] = mapColor;
                    else
                        displayPixels[y * textureSize + x] = new Color(0.1f, 0.2f, 0.25f);
                }
                else
                {
                    displayPixels[y * textureSize + x] = Color.gray;
                }
            }
        }

        minimapTexture.SetPixels(displayPixels);
        minimapTexture.Apply();
        minimapImage.texture = minimapTexture;  
    }
}