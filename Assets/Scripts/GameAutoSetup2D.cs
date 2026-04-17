using UnityEngine;

/// <summary>
/// Ensures a playable 2D setup exists every time you press Play.
/// If Player is missing, it creates one automatically.
/// </summary>
public class GameAutoSetup2D : MonoBehaviour
{
    private static Sprite unitSprite;
    private static Sprite happyFaceSprite;
    private static Sprite happyTreeSprite;

    [Header("Level")]
    [SerializeField] private Vector2 levelSize = new Vector2(80f, 80f);
    [SerializeField] private float wallThickness = 2f;
    [SerializeField] private Color floorColor = new Color(0.18f, 0.18f, 0.18f, 1f);
    [SerializeField] private Color wallColor = new Color(0.65f, 0.65f, 0.65f, 1f);

    [Header("Random Trees")]
    [SerializeField] private int treeCount = 30;
    [SerializeField] private Vector2 treeSizeRange = new Vector2(1.4f, 2.4f);
    [SerializeField] private float treeEdgePadding = 3f;
    [SerializeField] private float treePlayerSpawnClearRadius = 4f;

    [Header("Enemies")]
    [SerializeField] private int enemyCount = 12;
    [SerializeField] private Vector2 enemySizeRange = new Vector2(1.1f, 1.6f);
    [SerializeField] private float enemyEdgePadding = 2.5f;
    [SerializeField] private float enemySpawnClearRadius = 6f;
    [SerializeField] private float enemyHealth = 20f;
    [SerializeField] private float enemyXpReward = 6f;
    [SerializeField] private bool spawnEnemiesOverTime = true;
    [SerializeField] private float enemySpawnInterval = 4f;
    [Tooltip("Set <= 0 for unlimited enemies.")]
    [SerializeField] private int maxEnemiesAlive = 0;

    [Header("Arrow Pickup")]
    [SerializeField] private bool spawnArrowPickupOnLoad = true;
    [SerializeField] private float arrowPickupEdgePadding = 3f;

    [Header("Portal")]
    [SerializeField] private bool spawnPortalOnLoad = true;
    [SerializeField] private float portalEdgePadding = 3f;

    [Header("Player Spawn")]
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;
    [SerializeField] private Vector3 playerScale = Vector3.one;
    [SerializeField] private Color playerColor = Color.white;
    [SerializeField] private bool useHappyFacePixelSprite = true;

    [Header("Camera")]
    [SerializeField] private bool attachSimpleCameraFollowIfMissing = true;

    private Transform enemiesRoot;
    private float levelHalfWidth;
    private float levelHalfHeight;
    private float nextEnemySpawnTime;
    private Transform pickupsRoot;
    private Transform portalsRoot;
    private bool keySpawned;
    private bool cameraReady;

    private void Awake()
    {
        EnsureLevelExists();
        EnsurePlayerExists();
        EnsureCameraReady();
        EnsureGameFlowUi();
        EnsureSnowEffect();
        EnsurePickupRoot();
        EnsurePortalRoot();
        SpawnArrowPickupOnLoad();
        SpawnPortalOnLoad();

        nextEnemySpawnTime = Time.time + Mathf.Max(0.25f, enemySpawnInterval);
    }

    private void Update()
    {
        HandleEnemySpawnOverTime();

        if (!cameraReady)
        {
            EnsureCameraReady();
        }
    }

    private void EnsureLevelExists()
    {
        Transform levelRoot = transform.Find("AutoLevel");
        if (levelRoot == null)
        {
            GameObject newRoot = new GameObject("AutoLevel");
            newRoot.transform.SetParent(transform);
            levelRoot = newRoot.transform;
        }

        // Rebuild so changes to size/thickness always apply each run.
        for (int i = levelRoot.childCount - 1; i >= 0; i--)
        {
            Transform child = levelRoot.GetChild(i);
            Destroy(child.gameObject);
        }

        // Floor
        GameObject floor = CreateVisualRect("Floor", levelRoot, Vector2.zero, levelSize, floorColor, sortingOrder: -1);
        floor.layer = 0;

        // Walls (with colliders)
        float halfW = levelSize.x * 0.5f;
        float halfH = levelSize.y * 0.5f;
        levelHalfWidth = halfW;
        levelHalfHeight = halfH;

        CreateWall("WallTop", levelRoot, new Vector2(0f, halfH + wallThickness * 0.5f), new Vector2(levelSize.x + wallThickness * 2f, wallThickness));
        CreateWall("WallBottom", levelRoot, new Vector2(0f, -halfH - wallThickness * 0.5f), new Vector2(levelSize.x + wallThickness * 2f, wallThickness));
        CreateWall("WallLeft", levelRoot, new Vector2(-halfW - wallThickness * 0.5f, 0f), new Vector2(wallThickness, levelSize.y));
        CreateWall("WallRight", levelRoot, new Vector2(halfW + wallThickness * 0.5f, 0f), new Vector2(wallThickness, levelSize.y));

        GenerateRandomTrees(levelRoot, halfW, halfH);
        GenerateEnemies(levelRoot, halfW, halfH);

        Debug.Log("GameAutoSetup2D: Created auto level (floor + collision walls).");
    }

    private void GenerateEnemies(Transform levelRoot, float halfW, float halfH)
    {
        GameObject enemiesRootObject = new GameObject("Enemies");
        enemiesRootObject.transform.SetParent(levelRoot);
        enemiesRootObject.transform.localPosition = Vector3.zero;
        enemiesRoot = enemiesRootObject.transform;

        float minX = -halfW + enemyEdgePadding;
        float maxX = halfW - enemyEdgePadding;
        float minY = -halfH + enemyEdgePadding;
        float maxY = halfH - enemyEdgePadding;

        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 pos;
            int tries = 0;

            do
            {
                pos = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
                tries++;
            }
            while (tries < 30 && Vector2.Distance(pos, new Vector2(spawnPosition.x, spawnPosition.y)) < enemySpawnClearRadius);

            float size = Random.Range(enemySizeRange.x, enemySizeRange.y);
            CreateEnemy(enemiesRoot, pos, size);
        }
    }

    private void HandleEnemySpawnOverTime()
    {
        if (!spawnEnemiesOverTime) return;
        if (enemiesRoot == null) return;
        if (Time.time < nextEnemySpawnTime) return;

        nextEnemySpawnTime = Time.time + Mathf.Max(0.25f, enemySpawnInterval);

        if (maxEnemiesAlive > 0 && enemiesRoot.childCount >= maxEnemiesAlive)
        {
            return;
        }

        SpawnSingleRandomEnemy();
    }

    private void SpawnSingleRandomEnemy()
    {
        float minX = -levelHalfWidth + enemyEdgePadding;
        float maxX = levelHalfWidth - enemyEdgePadding;
        float minY = -levelHalfHeight + enemyEdgePadding;
        float maxY = levelHalfHeight - enemyEdgePadding;

        Vector2 pos = Vector2.zero;
        int tries = 0;
        do
        {
            pos = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
            tries++;
        }
        while (tries < 30 && Vector2.Distance(pos, new Vector2(spawnPosition.x, spawnPosition.y)) < enemySpawnClearRadius);

        float size = Random.Range(enemySizeRange.x, enemySizeRange.y);
        CreateEnemy(enemiesRoot, pos, size);
    }

    private void GenerateRandomTrees(Transform levelRoot, float halfW, float halfH)
    {
        GameObject treesRoot = new GameObject("Trees");
        treesRoot.transform.SetParent(levelRoot);
        treesRoot.transform.localPosition = Vector3.zero;

        float minX = -halfW + treeEdgePadding;
        float maxX = halfW - treeEdgePadding;
        float minY = -halfH + treeEdgePadding;
        float maxY = halfH - treeEdgePadding;

        for (int i = 0; i < treeCount; i++)
        {
            Vector2 pos;
            int tries = 0;

            do
            {
                pos = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
                tries++;
            }
            while (tries < 20 && Vector2.Distance(pos, new Vector2(spawnPosition.x, spawnPosition.y)) < treePlayerSpawnClearRadius);

            float size = Random.Range(treeSizeRange.x, treeSizeRange.y);
            CreateTreeObstacle(treesRoot.transform, pos, size);
        }
    }

    private void EnsurePlayerExists()
    {
        PlayerMovement2D existing = FindObjectOfType<PlayerMovement2D>();
        if (existing != null)
        {
            EnsurePlayerComponents(existing.gameObject);
            EnsurePlayerVisual(existing.gameObject);
            EnsurePlayerCombat(existing.gameObject);
            EnsurePlayerEffects(existing.gameObject);
            return;
        }

        GameObject player = new GameObject("Player");
        player.transform.position = spawnPosition;
        player.transform.localScale = playerScale;
        player.tag = "Player";

        EnsurePlayerVisual(player);

        EnsurePlayerComponents(player);
        player.AddComponent<PlayerMovement2D>();
        player.AddComponent<PlayerStats>();
        EnsurePlayerCombat(player);
        EnsurePlayerEffects(player);

        Debug.Log("GameAutoSetup2D: Player was missing, so one was created automatically.");
    }

    private void EnsureCameraReady()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        cam.orthographic = true;
        cam.orthographicSize = 12f;
        Vector3 pos = cam.transform.position;
        cam.transform.position = new Vector3(pos.x, pos.y, -10f);

        if (!attachSimpleCameraFollowIfMissing) return;

        if (cam.GetComponent<CameraFollowSimple2D>() == null)
        {
            cam.gameObject.AddComponent<CameraFollowSimple2D>();
            Debug.Log("GameAutoSetup2D: Added CameraFollowSimple2D to Main Camera.");
        }

        cameraReady = true;
    }

    private Sprite CreateBuiltInSquareSprite()
    {
        if (unitSprite != null)
        {
            return unitSprite;
        }

        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();

        Rect rect = new Rect(0, 0, 1, 1);
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        unitSprite = Sprite.Create(tex, rect, pivot, 1f);
        return unitSprite;
    }

    private Sprite CreateHappyFaceSprite()
    {
        if (happyFaceSprite != null)
        {
            return happyFaceSprite;
        }

        const int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color face = new Color(1f, 0.93f, 0.35f, 1f);
        Color eye = new Color(0.08f, 0.08f, 0.08f, 1f);
        Color mouth = new Color(0.12f, 0.12f, 0.12f, 1f);

        // Clear
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                tex.SetPixel(x, y, transparent);
            }
        }

        // Face fill (simple rounded-ish square)
        for (int y = 2; y <= 13; y++)
        {
            for (int x = 2; x <= 13; x++)
            {
                tex.SetPixel(x, y, face);
            }
        }

        // Trim corners for a softer look
        tex.SetPixel(2, 2, transparent);
        tex.SetPixel(13, 2, transparent);
        tex.SetPixel(2, 13, transparent);
        tex.SetPixel(13, 13, transparent);

        // Eyes
        tex.SetPixel(5, 9, eye);
        tex.SetPixel(10, 9, eye);

        // Happy mouth
        tex.SetPixel(5, 5, mouth);
        tex.SetPixel(6, 4, mouth);
        tex.SetPixel(7, 4, mouth);
        tex.SetPixel(8, 4, mouth);
        tex.SetPixel(9, 4, mouth);
        tex.SetPixel(10, 5, mouth);

        tex.Apply();

        happyFaceSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return happyFaceSprite;
    }

    private Sprite CreateHappyTreeSprite()
    {
        if (happyTreeSprite != null)
        {
            return happyTreeSprite;
        }

        const int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color t = new Color(0f, 0f, 0f, 0f);
        Color leaf = new Color(0.2f, 0.74f, 0.24f, 1f);
        Color trunk = new Color(0.45f, 0.26f, 0.08f, 1f);
        Color eye = new Color(0.08f, 0.08f, 0.08f, 1f);
        Color mouth = new Color(0.1f, 0.1f, 0.1f, 1f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                tex.SetPixel(x, y, t);
            }
        }

        // Leaf canopy
        for (int y = 6; y <= 14; y++)
        {
            for (int x = 2; x <= 13; x++)
            {
                tex.SetPixel(x, y, leaf);
            }
        }

        // Trunk
        for (int y = 1; y <= 6; y++)
        {
            for (int x = 6; x <= 9; x++)
            {
                tex.SetPixel(x, y, trunk);
            }
        }

        // Happy face in canopy
        tex.SetPixel(6, 10, eye);
        tex.SetPixel(9, 10, eye);
        tex.SetPixel(6, 8, mouth);
        tex.SetPixel(7, 7, mouth);
        tex.SetPixel(8, 7, mouth);
        tex.SetPixel(9, 8, mouth);

        tex.Apply();
        happyTreeSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.1f), size);
        return happyTreeSprite;
    }

    private GameObject CreateVisualRect(string name, Transform parent, Vector2 position, Vector2 size, Color color, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.localPosition = new Vector3(position.x, position.y, 0f);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = CreateBuiltInSquareSprite();
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        return go;
    }

    private void CreateWall(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject wall = CreateVisualRect(name, parent, position, size, wallColor, sortingOrder: 2);
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.isTrigger = false;
    }

    private void CreateTreeObstacle(Transform parent, Vector2 position, float size)
    {
        GameObject tree = new GameObject("HappyTree");
        tree.transform.SetParent(parent);
        tree.transform.localPosition = new Vector3(position.x, position.y, 0f);
        tree.transform.localScale = new Vector3(size, size, 1f);

        SpriteRenderer sr = tree.AddComponent<SpriteRenderer>();
        sr.sprite = CreateHappyTreeSprite();
        sr.sortingOrder = 2;

        BoxCollider2D col = tree.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
        col.offset = new Vector2(0f, 0.45f);
        col.size = new Vector2(0.65f, 0.9f);
    }

    private void EnsurePlayerComponents(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = player.AddComponent<Rigidbody2D>();
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        Collider2D col = player.GetComponent<Collider2D>();
        if (col == null)
        {
            col = player.AddComponent<BoxCollider2D>();
        }

        col.isTrigger = false;
    }

    private void EnsurePlayerVisual(GameObject player)
    {
        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = player.AddComponent<SpriteRenderer>();
        }

        sr.sprite = useHappyFacePixelSprite ? CreateHappyFaceSprite() : CreateBuiltInSquareSprite();
        sr.color = playerColor;
        sr.sortingOrder = 3;
    }

    private void EnsurePlayerCombat(GameObject player)
    {
        if (player.GetComponent<PlayerAutoShooter2D>() == null)
        {
            player.AddComponent<PlayerAutoShooter2D>();
        }
    }

    private void EnsurePlayerEffects(GameObject player)
    {
        if (player.GetComponent<PlayerHitFlash2D>() == null)
        {
            player.AddComponent<PlayerHitFlash2D>();
        }

        if (player.GetComponent<PlayerDamageBar2D>() == null)
        {
            player.AddComponent<PlayerDamageBar2D>();
        }
    }

    private void CreateEnemy(Transform parent, Vector2 position, float size)
    {
        GameObject enemy = new GameObject("EnemySadFace");
        enemy.transform.SetParent(parent);
        enemy.transform.localPosition = new Vector3(position.x, position.y, 0f);
        enemy.transform.localScale = new Vector3(size, size, 1f);

        EnemySadFace2D enemyScript = enemy.AddComponent<EnemySadFace2D>();
        float levelMultiplier = Mathf.Pow(2f, Mathf.Max(0, RunProgress2D.CurrentLevel - 1));
        enemyScript.Configure(enemyHealth * levelMultiplier, enemyXpReward);
    }

    private void EnsureGameFlowUi()
    {
        if (GetComponent<GameFlowUi2D>() == null)
        {
            gameObject.AddComponent<GameFlowUi2D>();
        }
    }

    private void EnsureSnowEffect()
    {
        if (GetComponent<SnowEffect2D>() == null)
        {
            gameObject.AddComponent<SnowEffect2D>();
        }
    }

    private void EnsurePickupRoot()
    {
        Transform existing = transform.Find("ArrowPickups");
        if (existing != null)
        {
            pickupsRoot = existing;
            return;
        }

        GameObject root = new GameObject("ArrowPickups");
        root.transform.SetParent(transform);
        root.transform.localPosition = Vector3.zero;
        pickupsRoot = root.transform;
    }

    private void EnsurePortalRoot()
    {
        Transform existing = transform.Find("Portals");
        if (existing != null)
        {
            portalsRoot = existing;
            return;
        }

        GameObject root = new GameObject("Portals");
        root.transform.SetParent(transform);
        root.transform.localPosition = Vector3.zero;
        portalsRoot = root.transform;
    }

    private void SpawnArrowPickupOnLoad()
    {
        if (!spawnArrowPickupOnLoad) return;
        if (pickupsRoot == null) return;
        if (pickupsRoot.childCount > 0)
        {
            return;
        }

        SpawnSingleArrowPickup();
    }

    private void SpawnSingleArrowPickup()
    {
        Vector2 pos = GetRandomMapPosition(arrowPickupEdgePadding);

        GameObject pickup = new GameObject("ExtraArrowPickup");
        pickup.transform.SetParent(pickupsRoot);
        pickup.transform.position = new Vector3(pos.x, pos.y, 0f);
        pickup.transform.localScale = new Vector3(0.6f, 0.6f, 1f);

        SpriteRenderer sr = pickup.AddComponent<SpriteRenderer>();
        sr.sprite = CreateBuiltInSquareSprite();
        sr.color = new Color(0.6f, 1f, 1f, 1f);
        sr.sortingOrder = 15;

        CircleCollider2D col = pickup.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        pickup.AddComponent<ExtraArrowPickup2D>();
    }

    public void SpawnKeyPickupAtRandom()
    {
        if (pickupsRoot == null) return;
        if (keySpawned) return;

        Vector2 pos = GetKeySpawnPositionNearPlayer();
        keySpawned = true;

        GameObject pickup = new GameObject("PortalKeyPickup");
        pickup.transform.SetParent(pickupsRoot);
        pickup.transform.position = new Vector3(pos.x, pos.y, 0f);
        pickup.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        SpriteRenderer sr = pickup.AddComponent<SpriteRenderer>();
        sr.sprite = CreateBuiltInSquareSprite();
        sr.color = new Color(1f, 0.92f, 0.3f, 1f);
        sr.sortingOrder = 16;

        CircleCollider2D col = pickup.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        pickup.AddComponent<KeyPickup2D>();

        DamageNumber2D.Spawn(pickup.transform.position + Vector3.up * 0.9f, "KEY SPAWNED", new Color(1f, 0.95f, 0.3f, 1f));
        Debug.Log($"GameAutoSetup2D: Spawned key pickup at {pickup.transform.position}");
    }

    private void SpawnPortalOnLoad()
    {
        if (!spawnPortalOnLoad) return;
        if (portalsRoot == null) return;
        if (portalsRoot.childCount > 0) return;

        Vector2 pos = GetRandomMapPosition(portalEdgePadding);

        GameObject portal = new GameObject("Portal");
        portal.transform.SetParent(portalsRoot);
        portal.transform.position = new Vector3(pos.x, pos.y, 0f);
        portal.transform.localScale = new Vector3(1f, 1f, 1f);

        SpriteRenderer sr = portal.AddComponent<SpriteRenderer>();
        sr.sprite = CreateBuiltInSquareSprite();
        sr.color = new Color(0.6f, 0.2f, 1f, 0.9f);
        sr.sortingOrder = 14;

        CircleCollider2D col = portal.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.9f;

        portal.AddComponent<Portal2D>();
    }

    private Vector2 GetRandomMapPosition(float edgePadding)
    {
        float minX = -levelHalfWidth + edgePadding;
        float maxX = levelHalfWidth - edgePadding;
        float minY = -levelHalfHeight + edgePadding;
        float maxY = levelHalfHeight - edgePadding;
        return new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
    }

    private Vector2 GetKeySpawnPositionNearPlayer()
    {
        PlayerMovement2D player = FindObjectOfType<PlayerMovement2D>();
        if (player == null)
        {
            return GetRandomMapPosition(arrowPickupEdgePadding);
        }

        Vector2 center = player.transform.position;
        for (int i = 0; i < 20; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(5f, 10f);
            Vector2 candidate = center + offset;

            if (candidate.x < -levelHalfWidth + arrowPickupEdgePadding) continue;
            if (candidate.x > levelHalfWidth - arrowPickupEdgePadding) continue;
            if (candidate.y < -levelHalfHeight + arrowPickupEdgePadding) continue;
            if (candidate.y > levelHalfHeight - arrowPickupEdgePadding) continue;

            return candidate;
        }

        return GetRandomMapPosition(arrowPickupEdgePadding);
    }
}
