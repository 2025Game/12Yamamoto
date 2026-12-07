using System.Collections;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    [Header("亀のブロック")]
    [SerializeField] private Transform turtleAssembly;

    [Header("次のブロック表示")]
    [SerializeField] private NextBlockPreviewController previewController;

    [Header("落下設定")]
    [SerializeField] private float spawnHeight = 10f;

    [SerializeField] private float fallSpeed = 0.8f;

    [SerializeField] private float waitAfterLanding = 0.5f;

    private Transform[] blocks;
    private Vector3[] targetPositions;
    private Quaternion[] targetRotations;

    void Start()
    {
        StartCoroutine(DropSequence());
    }

    IEnumerator DropSequence()
    {
        if (turtleAssembly == null)
        {
            Debug.LogWarning("TurtleAssemblyが設定されていません！");
            yield break;
        }

        int count = turtleAssembly.childCount;

        blocks = new Transform[count];
        targetPositions = new Vector3[count];
        targetRotations = new Quaternion[count];

        // 全ブロックの位置と回転を保存
        for (int i = 0; i < count; i++)
        {
            blocks[i] = turtleAssembly.GetChild(i);

            targetPositions[i] = blocks[i].position;
            targetRotations[i] = blocks[i].rotation;

            blocks[i].gameObject.SetActive(false);
        }

        Debug.Log("ブロック数：" + count);

        // 1個ずつ順番に落下
        for (int i = 0; i < count; i++)
        {
            Transform block = blocks[i];

            block.gameObject.SetActive(true);

            block.position =
                targetPositions[i] + Vector3.up * spawnHeight;

            block.rotation = targetRotations[i];

            // Rigidbodyの設定
            Rigidbody rb = block.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            // GridBlockControllerを取得
            GridBlockController controller =
                block.GetComponent<GridBlockController>();

            if (controller == null)
            {
                Debug.LogError(
                    block.name + " にGridBlockControllerがありません！");
                yield break;
            }

            // 落下速度を設定
            controller.SetFallSpeed(fallSpeed);

            controller.enabled = true;

            // 次のブロックをプレビュー表示
            if (previewController != null)
            {
                if (i + 1 < count)
                {
                    previewController.ShowPreview(blocks[i + 1]);
                }
                else
                {
                    previewController.ClearPreview();
                }
            }

            yield return null;

            // 着地するまで待つ
            while (controller.enabled && !controller.IsLanded)
            {
                yield return null;
            }

            if (!controller.enabled)
            {
                Debug.LogError(
                    block.name + " の初期化に失敗しました！");
                yield break;
            }

            Debug.Log(block.name + " が着地しました！");

            yield return new WaitForSeconds(waitAfterLanding);
        }

        if (previewController != null)
        {
            previewController.ClearPreview();
        }

        Debug.Log("亀の組み立てが完成しました！");
    }
}