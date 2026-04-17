using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class ArrowProjectile2D : MonoBehaviour
{
    private static Sprite cachedArrowSprite;
    private static Material cachedTrailMaterial;

    private Vector2 direction;
    private float speed;
    private float lifeTime;
    private float damage;
    private float timer;
    private GameObject owner;
    private Rigidbody2D rb;

    public void Initialize(Vector2 dir, float projectileSpeed, float projectileLifeTime, float projectileDamage, GameObject projectileOwner)
    {
        direction = dir.normalized;
        speed = Mathf.Max(0.1f, projectileSpeed);
        lifeTime = Mathf.Max(0.1f, projectileLifeTime);
        damage = Mathf.Max(0.1f, projectileDamage);
        owner = projectileOwner;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col == null)
        {
            col = gameObject.AddComponent<CircleCollider2D>();
        }
        col.isTrigger = true;
        col.radius = 0.15f;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = CreateArrowSprite();
        sr.color = new Color(1f, 0.95f, 0.2f, 1f);
        sr.sortingOrder = 20;

        transform.localScale = new Vector3(0.9f, 0.35f, 1f);

        TrailRenderer trail = gameObject.AddComponent<TrailRenderer>();
        trail.time = 0.15f;
        trail.startWidth = 0.22f;
        trail.endWidth = 0.03f;
        trail.minVertexDistance = 0.02f;
        trail.sortingOrder = 19;
        trail.material = GetTrailMaterial();
        trail.startColor = new Color(1f, 0.85f, 0.2f, 0.9f);
        trail.endColor = new Color(1f, 0.3f, 0.1f, 0f);
    }

    private void Start()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (owner != null && (other.gameObject == owner || other.transform.IsChildOf(owner.transform)))
        {
            return;
        }

        if (other.GetComponent<ArrowProjectile2D>() != null || other.GetComponentInParent<ArrowProjectile2D>() != null)
        {
            return;
        }

        EnemySadFace2D enemy = other.GetComponent<EnemySadFace2D>();
        if (enemy == null)
        {
            enemy = other.GetComponentInParent<EnemySadFace2D>();
        }

        if (enemy != null)
        {
            enemy.TakeHit(damage, owner);
        }

        Destroy(gameObject);
    }

    private Sprite CreateArrowSprite()
    {
        if (cachedArrowSprite != null)
        {
            return cachedArrowSprite;
        }

        Texture2D tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color clear = new Color(0f, 0f, 0f, 0f);
        Color arrow = new Color(1f, 1f, 1f, 1f);

        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                tex.SetPixel(x, y, clear);
            }
        }

        // bright bolt body (chunkier so it's easy to see)
        for (int y = 2; y <= 5; y++)
        {
            for (int x = 1; x <= 6; x++)
            {
                tex.SetPixel(x, y, arrow);
            }
        }

        // pointed front
        tex.SetPixel(7, 3, arrow);
        tex.SetPixel(7, 4, arrow);
        tex.SetPixel(0, 3, arrow);
        tex.SetPixel(0, 4, arrow);

        tex.Apply();
        cachedArrowSprite = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
        return cachedArrowSprite;
    }

    private Material GetTrailMaterial()
    {
        if (cachedTrailMaterial != null)
        {
            return cachedTrailMaterial;
        }

        Shader shader = Shader.Find("Sprites/Default");
        cachedTrailMaterial = new Material(shader);
        return cachedTrailMaterial;
    }
}
