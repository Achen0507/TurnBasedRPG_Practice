using UnityEngine;

[ExecuteAlways] 
public class TreeScale : MonoBehaviour
{
    [Header("缩放设置")]
    [Tooltip("宽度缩放倍数")]
    public float widthScale = 1f;

    [Tooltip("高度缩放倍数")]
    public float heightScale = 1f;

    [Header("批量操作")]
    [Tooltip("是否应用到所有已存在的树")]
    public bool applyToExistingTrees = false;

    [Tooltip("是否在新绘制时自动应用（可选）")]
    public bool applyToNewTrees = true;

    private Terrain terrain;
    private TerrainData terrainData;

    private float originalWidthScale = 1f;
    private float originalHeightScale = 1f;

    void Awake()
    {
        terrain = GetComponent<Terrain>();
        if (terrain == null)
        {
            return;
        }

        terrainData = terrain.terrainData;

        originalWidthScale = widthScale;
        originalHeightScale = heightScale;
    }


    /// <summary>
    /// 批量调整所有已存在的树的缩放
    /// </summary>
    [ContextMenu("批量调整所有树")]
    public void ScaleAllExistingTrees()
    {
        if (terrainData == null) return;

        TreeInstance[] trees = terrainData.treeInstances;

        for (int i = 0; i < trees.Length; i++)
        {
            trees[i].widthScale *= widthScale;
            trees[i].heightScale *= heightScale;
        }

        terrainData.treeInstances = trees;
    }
    /// <summary>
    /// 重置所有树的缩放为 1
    /// </summary>
    [ContextMenu("重置所有树缩放")]
    public void ResetAllTreesScale()
    {
        if (terrainData == null) return;

        TreeInstance[] trees = terrainData.treeInstances;

        for (int i = 0; i < trees.Length; i++)
        {
            trees[i].widthScale = 1f;
            trees[i].heightScale = 1f;
        }

        terrainData.treeInstances = trees;
    }

    /// <summary>
    /// 设置新树的默认缩放（不影响已存在的树）
    /// </summary>
    void Update()
    {
        if (!Application.isPlaying && applyToNewTrees)
        {
            if (terrainData != null)
            {
                int currentTreeCount = terrainData.treeInstanceCount;
                if (currentTreeCount > lastTreeCount)
                {
                    AdjustNewTrees(currentTreeCount - lastTreeCount);
                }
                lastTreeCount = currentTreeCount;
            }
        }
    }
    private int lastTreeCount = 0;

    void OnEnable()
    {
        if (terrainData != null)
        {
            lastTreeCount = terrainData.treeInstanceCount;
        }
    }

    private void AdjustNewTrees(int newTreeCount)
    {
        if (newTreeCount <= 0 || terrainData == null) return;

        TreeInstance[] trees = terrainData.treeInstances;
        int startIndex = trees.Length - newTreeCount;

        for (int i = startIndex; i < trees.Length; i++)
        {
            trees[i].widthScale *= widthScale;
            trees[i].heightScale *= heightScale;
        }

        terrainData.treeInstances = trees;
    }

    void OnValidate()
    {
        if (applyToExistingTrees && (widthScale != originalWidthScale || heightScale != originalHeightScale))
        {
            ScaleAllExistingTrees();
            originalWidthScale = widthScale;
            originalHeightScale = heightScale;
        }
    }
}
