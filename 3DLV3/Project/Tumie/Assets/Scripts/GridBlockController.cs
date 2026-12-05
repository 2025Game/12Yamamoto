using UnityEngine;

public class GridBlockController : MonoBehaviour
{
    [Header("グリッド設定")]
    [SerializeField] private GridManager gridManager;

    [Header("床設定")]
    [SerializeField] private BoxCollider groundCollider;

    [Header("ブロック着地判定")]
    [SerializeField] private BlockLandingChecker landingChecker;

    [Header("移動設定")]
    [SerializeField] private float moveInterval = 0.15f;

    [Header("落下設定")]
    [SerializeField] private float fallSpeed = 0.8f;

    [Header("高速落下設定")]
    [SerializeField] private float fastFallMultiplier = 8f;

    private Collider blockCollider;

    private int gridX;
    private int gridZ;

    private float moveTimer;

    private bool isLanded;

    public bool IsLanded
    {
        get { return isLanded; }
    }

    public void SetFallSpeed(float speed)
    {
        fallSpeed = speed;
    }

    void Start()
    {
        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }

        if (groundCollider == null)
        {
            GameObject ground =
                GameObject.FindGameObjectWithTag("Ground");

            if (ground != null)
            {
                groundCollider =
                    ground.GetComponent<BoxCollider>();
            }
        }

        blockCollider = GetComponent<Collider>();

        if (landingChecker == null)
        {
            landingChecker = GetComponent<BlockLandingChecker>();
        }

        if (gridManager == null ||
            groundCollider == null ||
            blockCollider == null ||
            landingChecker == null)
        {
            Debug.LogError("必要なコンポーネントが見つかりません。");
            enabled = false;
            return;
        }

        transform.position =
            gridManager.SnapToGrid(transform.position);

        UpdateGridPosition();
    }

    void Update()
    {
        if (isLanded)
        {
            return;
        }

        RotateBlock();

        moveTimer += Time.deltaTime;

        if (moveTimer >= moveInterval)
        {
            MoveBlock();
            moveTimer = 0f;
        }

        FallBlock();
    }

    // 移動
    void MoveBlock()
    {
        int moveX = 0;
        int moveZ = 0;

        if (Input.GetKey(KeyCode.LeftArrow))
            moveX = -1;

        if (Input.GetKey(KeyCode.RightArrow))
            moveX = 1;

        if (Input.GetKey(KeyCode.UpArrow))
            moveZ = 1;

        if (Input.GetKey(KeyCode.DownArrow))
            moveZ = -1;

        if (moveX == 0 && moveZ == 0)
            return;

        int nextX = gridX + moveX;
        int nextZ = gridZ + moveZ;

        if (!CanMoveTo(nextX, nextZ))
            return;

        gridX = nextX;
        gridZ = nextZ;

        UpdateWorldPosition();
    }

    // 横回転・縦回転
    void RotateBlock()
    {
        // 横回転（Y軸）
        if (Input.GetKeyDown(KeyCode.A))
        {
            transform.Rotate(0f, -90f, 0f, Space.World);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            transform.Rotate(0f, 90f, 0f, Space.World);
        }

        // 縦回転（X軸）
        if (Input.GetKeyDown(KeyCode.Q))
        {
            transform.Rotate(-90f, 0f, 0f, Space.World);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            transform.Rotate(90f, 0f, 0f, Space.World);
        }
    }

    // フィールド内の移動判定
    bool CanMoveTo(int nextX, int nextZ)
    {
        Vector3 origin = gridManager.gridOrigin;

        Vector3 nextPosition = new Vector3(
            origin.x + nextX * gridManager.cellSize,
            transform.position.y,
            origin.z + nextZ * gridManager.cellSize
        );

        Vector3 centerOffset =
            blockCollider.bounds.center - transform.position;

        Vector3 nextCenter = nextPosition + centerOffset;

        Vector3 extents = blockCollider.bounds.extents;

        float minX = origin.x - gridManager.cellSize * 0.5f;
        float maxX = origin.x +
            (gridManager.width - 0.5f) * gridManager.cellSize;

        float minZ = origin.z - gridManager.cellSize * 0.5f;
        float maxZ = origin.z +
            (gridManager.depth - 0.5f) * gridManager.cellSize;

        return
            nextCenter.x - extents.x >= minX &&
            nextCenter.x + extents.x <= maxX &&
            nextCenter.z - extents.z >= minZ &&
            nextCenter.z + extents.z <= maxZ;
    }

    // 落下と着地
    void FallBlock()
    {
        float groundTop = groundCollider.bounds.max.y;

        float blockBottom = blockCollider.bounds.min.y;

        // Spaceを押している間は高速落下
        float currentFallSpeed = fallSpeed;

        if (Input.GetKey(KeyCode.Space))
        {
            currentFallSpeed *= fastFallMultiplier;
        }

        float fallDistance = currentFallSpeed * Time.deltaTime;

        float distanceToGround = blockBottom - groundTop;

        float nextBottom = blockBottom - fallDistance;

        // 床への着地
        if (distanceToGround <= fallDistance)
        {
            transform.position +=
                Vector3.down * Mathf.Max(0f, distanceToGround);

            isLanded = true;

            Debug.Log("床に着地しました！");
            return;
        }

        // ブロックへの着地
        float landingHeight;

        bool foundBlock = landingChecker.TryGetLandingHeight(
            blockBottom,
            nextBottom,
            out landingHeight
        );

        if (foundBlock && nextBottom <= landingHeight)
        {
            transform.position +=
                Vector3.up * (landingHeight - blockBottom);

            isLanded = true;

            Debug.Log("ほかのブロックの上に着地しました！");
            return;
        }

        transform.position +=
            Vector3.down * fallDistance;
    }

    // グリッド位置を更新
    void UpdateWorldPosition()
    {
        Vector3 origin = gridManager.gridOrigin;

        transform.position = new Vector3(
            origin.x + gridX * gridManager.cellSize,
            transform.position.y,
            origin.z + gridZ * gridManager.cellSize
        );
    }

    // 現在のグリッド座標を取得
    void UpdateGridPosition()
    {
        Vector3 origin = gridManager.gridOrigin;

        gridX = Mathf.RoundToInt(
            (transform.position.x - origin.x) /
            gridManager.cellSize
        );

        gridZ = Mathf.RoundToInt(
            (transform.position.z - origin.z) /
            gridManager.cellSize
        );
    }
}