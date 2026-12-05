using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("グリッド設定")]
    public float cellSize = 1f;

    [Header("フィールドの大きさ")]
    public int width = 16;
    public int depth = 16;

    [Header("フィールドの開始位置")]
    public Vector3 gridOrigin = new Vector3(-7.5f, 0f, -7.5f);

    // ブロックの位置をマス目に合わせる
    public Vector3 SnapToGrid(Vector3 position)
    {
        Vector3 local = position - gridOrigin;

        float x = Mathf.Round(local.x / cellSize);
        float y = Mathf.Round(local.y / cellSize);
        float z = Mathf.Round(local.z / cellSize);

        return gridOrigin + new Vector3(
            x * cellSize,
            y * cellSize,
            z * cellSize
        );
    }

    // ワールド座標がグリッド内か確認
    public bool IsInsideGrid(Vector3 position)
    {
        Vector3 local = position - gridOrigin;

        int x = Mathf.RoundToInt(local.x / cellSize);
        int z = Mathf.RoundToInt(local.z / cellSize);

        return x >= 0 && x < width &&
               z >= 0 && z < depth;
    }

    // グリッド座標が範囲内か確認
    public bool IsInsideGrid(int x, int z)
    {
        return x >= 0 && x < width &&
               z >= 0 && z < depth;
    }
}