using UnityEngine;

public class NextBlockPreviewController : MonoBehaviour
{
    [Header("プレビューカメラ")]
    [SerializeField] private Camera previewCamera;

    [Header("表示設定")]
    [SerializeField]
    private Vector3 previewRotation =
        new Vector3(20f, 30f, 0f);

    [SerializeField] private float zoomPadding = 0.65f;

    [SerializeField] private float minimumSize = 1f;

    private GameObject previewObject;

    // 次のブロックを表示
    public void ShowPreview(Transform source)
    {
        ClearPreview();

        if (source == null || previewCamera == null)
        {
            return;
        }

        // 元のブロックを複製
        previewObject = Instantiate(
            source.gameObject,
            transform,
            false
        );

        previewObject.name = source.name + "_Preview";

        // 表示位置と回転を設定
        previewObject.transform.localPosition = Vector3.zero;
        previewObject.transform.localRotation =
            Quaternion.Euler(previewRotation);

        // 移動・着地処理を停止
        GridBlockController[] controllers =
            previewObject.GetComponentsInChildren<GridBlockController>(true);

        foreach (GridBlockController controller in controllers)
        {
            controller.enabled = false;
        }

        BlockLandingChecker[] checkers =
            previewObject.GetComponentsInChildren<BlockLandingChecker>(true);

        foreach (BlockLandingChecker checker in checkers)
        {
            checker.enabled = false;
        }

        // 物理演算を停止
        Rigidbody[] rigidbodies =
            previewObject.GetComponentsInChildren<Rigidbody>(true);

        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // 当たり判定を停止
        Collider[] colliders =
            previewObject.GetComponentsInChildren<Collider>(true);

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        // ブロックを表示
        previewObject.SetActive(true);

        // ブロックの大きさを取得
        Renderer[] renderers =
            previewObject.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.LogWarning("プレビュー用Rendererがありません。");
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        // ブロックの中心をプレビュー位置に合わせる
        previewObject.transform.position +=
            transform.position - bounds.center;

        float maxSize = Mathf.Max(
            bounds.size.x,
            bounds.size.y,
            bounds.size.z
        );

        // カメラのズームを自動調整
        previewCamera.orthographic = true;

        previewCamera.orthographicSize =
            Mathf.Max(minimumSize, maxSize * zoomPadding);

        // カメラの位置を自動調整
        float distance = maxSize * 2.5f + 2f;

        Vector3 viewDirection =
            new Vector3(0.35f, 0.55f, -1f).normalized;

        previewCamera.transform.position =
            transform.position + viewDirection * distance;

        previewCamera.transform.LookAt(transform.position);

        previewCamera.nearClipPlane = 0.1f;
        previewCamera.farClipPlane = distance + maxSize * 3f + 10f;
    }

    // 古いプレビューを削除
    public void ClearPreview()
    {
        if (previewObject != null)
        {
            Destroy(previewObject);
            previewObject = null;
        }
    }
}