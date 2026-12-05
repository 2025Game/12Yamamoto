using UnityEngine;

public class BlockLandingChecker : MonoBehaviour
{
    [Header("ブロック設定")]
    [SerializeField] private Collider blockCollider;

    [Header("判定設定")]
    [SerializeField] private LayerMask blockLayer;

    // 下にあるブロックの上面を探す
    public bool TryGetLandingHeight(
        float currentBottom,
        float nextBottom,
        out float landingHeight)
    {
        landingHeight = float.MinValue;

        if (blockCollider == null)
        {
            return false;
        }

        // Transformの変更を物理判定に反映
        Physics.SyncTransforms();

        Bounds bounds = blockCollider.bounds;

        float distance = Mathf.Abs(currentBottom - nextBottom);

        // 落下中のブロックが通過する範囲を調べる
        Vector3 center = new Vector3(
            bounds.center.x,
            (currentBottom + nextBottom) * 0.5f,
            bounds.center.z
        );

        Vector3 halfExtents = new Vector3(
            bounds.extents.x + 0.02f,
            distance * 0.5f + 0.02f,
            bounds.extents.z + 0.02f
        );

        Collider[] hits = Physics.OverlapBox(
            center,
            halfExtents,
            Quaternion.identity,
            blockLayer,
            QueryTriggerInteraction.Ignore
        );

        bool found = false;

        foreach (Collider hit in hits)
        {
            // 自分自身と、自分の子オブジェクトは除外
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
            {
                continue;
            }

            Bounds hitBounds = hit.bounds;

            // 横方向に重なっているか確認
            bool overlapsX =
                bounds.min.x < hitBounds.max.x &&
                bounds.max.x > hitBounds.min.x;

            bool overlapsZ =
                bounds.min.z < hitBounds.max.z &&
                bounds.max.z > hitBounds.min.z;

            if (!overlapsX || !overlapsZ)
            {
                continue;
            }

            // 下にあるブロックの上面を取得
            float top = hitBounds.max.y;

            // 今回の落下範囲内に上面があるか確認
            if (top <= currentBottom + 0.02f &&
                top >= nextBottom - 0.02f)
            {
                // 最も高い着地点を採用
                if (!found || top > landingHeight)
                {
                    landingHeight = top;
                    found = true;
                }
            }
        }

        return found;
    }
}