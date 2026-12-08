using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("カメラ切り替え速度")]
    [SerializeField] private float changeSpeed = 5f;

    [Header("カメラ設定")]
    [SerializeField] private Camera targetCamera;

    [Header("カメラ1：テトリス風")]
    [SerializeField]
    private Vector3 normalPosition =
        new Vector3(0f, 5f, -14f);

    [SerializeField]
    private Vector3 normalRotation =
        new Vector3(0f, 0f, 0f);

    [Header("カメラ2：真上")]
    [SerializeField]
    private Vector3 topPosition =
        new Vector3(0f, 16f, 0f);

    [SerializeField]
    private Vector3 topRotation =
        new Vector3(90f, 0f, 0f);

    [SerializeField] private float topSize = 18f;

    [Header("カメラ3：斜め")]
    [SerializeField]
    private Vector3 diagonalPosition =
        new Vector3(0f, 12f, -12f);

    [SerializeField]
    private Vector3 diagonalRotation =
        new Vector3(45f, 0f, 0f);

    private int currentMode = 0;

    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private float originalCameraSize;
    private float targetCameraSize;

    void Start()
    {
        if (targetCamera == null)
        {
            targetCamera = GetComponent<Camera>();
        }

        if (targetCamera == null)
        {
            Debug.LogError("Cameraが設定されていません！");
            enabled = false;
            return;
        }

        // 元のカメラサイズを保存
        originalCameraSize = targetCamera.orthographicSize;
        targetCameraSize = originalCameraSize;

        targetPosition = normalPosition;
        targetRotation = Quaternion.Euler(normalRotation);

        transform.position = targetPosition;
        transform.rotation = targetRotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            ChangeCamera();
        }

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * changeSpeed
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * changeSpeed
        );

        // 表示範囲を滑らかに変更
        targetCamera.orthographicSize = Mathf.Lerp(
            targetCamera.orthographicSize,
            targetCameraSize,
            Time.deltaTime * changeSpeed
        );
    }

    void ChangeCamera()
    {
        currentMode++;

        if (currentMode > 2)
        {
            currentMode = 0;
        }

        switch (currentMode)
        {
            // カメラ1
            case 0:
                targetPosition = normalPosition;
                targetRotation = Quaternion.Euler(normalRotation);
                targetCameraSize = originalCameraSize;
                break;

            // カメラ2：真上
            case 1:
                targetPosition = topPosition;
                targetRotation = Quaternion.Euler(topRotation);
                targetCameraSize = topSize;
                break;

            // カメラ3：斜め
            case 2:
                targetPosition = diagonalPosition;
                targetRotation = Quaternion.Euler(diagonalRotation);
                targetCameraSize = originalCameraSize;
                break;
        }
    }
}