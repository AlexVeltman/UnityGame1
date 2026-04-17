using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D))]
public class EnemySadFace2D : MonoBehaviour
{
    private static Sprite sadFaceSprite;

    [Header("Enemy Stats")]
    [SerializeField] private float maxHealth = 20f;
    [SerializeField] private float currentHealth = 20f;
    [SerializeField] private float xpReward = 6f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private float stopDistance = 0.65f;

    [Header("Attack")]
    [SerializeField] private float touchDamage = 8f;
    [SerializeField] private float attackInterval = 1f;

    private Rigidbody2D rb;
    private Transform playerTarget;
    private float nextDamageTime;

    public void Configure(float health, float rewardXp)
    {
        maxHealth = Mathf.Max(1f, health);
        currentHealth = maxHealth;
        xpReward = Mathf.Max(0f, rewardXp);
    }

    private void Awake()
    {
        SetupVisual();
        SetupPhysics();
    }

    private void Start()
    {
        FindPlayerTarget();
    }

    private void FixedUpdate()
    {
        if (playerTarget == null)
        {
            FindPlayerTarget();
            if (playerTarget == null) return;
        }

        Vector2 toPlayer = (Vector2)(playerTarget.position - transform.position);
        float distance = toPlayer.magnitude;

        if (distance <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 moveDir = toPlayer / Mathf.Max(distance, 0.0001f);
        rb.linearVelocity = moveDir * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryApplyContactDamage(collision.collider, true);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryApplyContactDamage(collision.collider, false);
    }

    public void TakeHit(float damage, GameObject attacker)
    {
        if (damage <= 0f) return;

        DamageNumber2D.Spawn(transform.position + Vector3.up * 0.9f, $"-{damage:0}", new Color(1f, 0.85f, 0.2f, 1f));

        currentHealth -= damage;
        if (currentHealth > 0f) return;

        if (attacker != null)
        {
            PlayerStats stats = attacker.GetComponent<PlayerStats>();
            if (stats == null)
            {
                stats = attacker.GetComponentInParent<PlayerStats>();
            }

            if (stats != null)
            {
                stats.AddExperience(xpReward);
            }
        }

        Destroy(gameObject);
    }

    private void SetupVisual()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = CreateSadFaceSprite();
        sr.color = new Color(1f, 0.35f, 0.35f, 1f);
        sr.sortingOrder = 5;
    }

    private void SetupPhysics()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col == null)
        {
            col = gameObject.AddComponent<CircleCollider2D>();
        }
        col.isTrigger = false;
        col.radius = 0.45f;
    }

    private void FindPlayerTarget()
    {
        GameObject taggedPlayer = GameObject.FindGameObjectWithTag("Player");
        if (taggedPlayer != null)
        {
            playerTarget = taggedPlayer.transform;
            return;
        }

        PlayerMovement2D player = FindObjectOfType<PlayerMovement2D>();
        if (player != null)
        {
            playerTarget = player.transform;
        }
    }

    private void TryApplyContactDamage(Collider2D other, bool forceNow)
    {
        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats == null)
        {
            stats = other.GetComponentInParent<PlayerStats>();
        }

        if (stats == null) return;
        if (!forceNow && Time.time < nextDamageTime) return;

        stats.TakeDamage(touchDamage);
        nextDamageTime = Time.time + Mathf.Max(0.05f, attackInterval);
    }

    private Sprite CreateSadFaceSprite()
    {
        if (sadFaceSprite != null)
        {
            return sadFaceSprite;
        }

        const int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color face = new Color(1f, 1f, 1f, 1f);
        Color detail = new Color(0.12f, 0.12f, 0.12f, 1f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                tex.SetPixel(x, y, transparent);
            }
        }

        for (int y = 2; y <= 13; y++)
        {
            for (int x = 2; x <= 13; x++)
            {
                tex.SetPixel(x, y, face);
            }
        }

        tex.SetPixel(2, 2, transparent);
        tex.SetPixel(13, 2, transparent);
        tex.SetPixel(2, 13, transparent);
        tex.SetPixel(13, 13, transparent);

        // eyes
        tex.SetPixel(5, 9, detail);
        tex.SetPixel(10, 9, detail);

        // sad mouth (upturned ends)
        tex.SetPixel(5, 4, detail);
        tex.SetPixel(6, 5, detail);
        tex.SetPixel(7, 5, detail);
        tex.SetPixel(8, 5, detail);
        tex.SetPixel(9, 5, detail);
        tex.SetPixel(10, 4, detail);

        tex.Apply();
        sadFaceSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return sadFaceSprite;
    }
}
