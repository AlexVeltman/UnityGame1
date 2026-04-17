using UnityEngine;

public class SwordSlash2D : MonoBehaviour
{
    private GameObject owner;
    private Vector2 facingDirection = Vector2.right;
    private float damage = 18f;
    private float range = 1.8f;
    private float arcAngle = 130f;
    private float duration = 0.14f;
    private float timer;

    private bool initialized;

    private const int ArcVisualSegments = 9;
    private const float ArcVisualThickness = 0.08f;

    public void Initialize(GameObject owner, Vector2 facingDirection, float damage, float range, float arcAngle, float duration)
    {
        this.owner = owner;
        this.facingDirection = facingDirection.sqrMagnitude > 0.0001f ? facingDirection.normalized : Vector2.right;
        this.damage = Mathf.Max(1f, damage);
        this.range = Mathf.Max(0.4f, range);
        this.arcAngle = Mathf.Clamp(arcAngle, 20f, 180f);
        this.duration = Mathf.Max(0.05f, duration);
        initialized = true;
    }

    private void Start()
    {
        if (!initialized)
        {
            Destroy(gameObject);
            return;
        }

        ApplyArcDamage();
        CreateSimpleSlashVisual();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }

    private void ApplyArcDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        float halfArc = arcAngle * 0.5f;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            if (hit == null) continue;

            EnemySadFace2D enemy = hit.GetComponent<EnemySadFace2D>();
            if (enemy == null)
            {
                enemy = hit.GetComponentInParent<EnemySadFace2D>();
            }

            if (enemy == null) continue;

            Vector2 toEnemy = (Vector2)(enemy.transform.position - transform.position);
            if (toEnemy.sqrMagnitude < 0.0001f)
            {
                enemy.TakeHit(damage, owner);
                continue;
            }

            float angleToEnemy = Vector2.Angle(facingDirection, toEnemy.normalized);
            if (angleToEnemy <= halfArc)
            {
                enemy.TakeHit(damage, owner);
            }
        }
    }

    private void CreateSimpleSlashVisual()
    {
        float centerAngle = Mathf.Atan2(facingDirection.y, facingDirection.x) * Mathf.Rad2Deg;
        float startAngle = centerAngle - arcAngle * 0.5f;
        float step = arcAngle / Mathf.Max(1, ArcVisualSegments - 1);

        float radius = range * 0.9f;
        float segmentLength = Mathf.Max(0.16f, range * 0.28f);

        for (int i = 0; i < ArcVisualSegments; i++)
        {
            float angle = startAngle + step * i;
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            GameObject segment = new GameObject("SlashArcSegment");
            segment.transform.SetParent(transform);
            segment.transform.localPosition = (Vector3)(dir * radius);
            segment.transform.localRotation = Quaternion.Euler(0f, 0f, angle + 90f);
            segment.transform.localScale = new Vector3(segmentLength, ArcVisualThickness, 1f);

            SpriteRenderer sr = segment.AddComponent<SpriteRenderer>();
            sr.sprite = CreateUnitSprite();

            float edgeFade = Mathf.Abs((i / (float)(ArcVisualSegments - 1)) - 0.5f) * 2f;
            float alpha = Mathf.Lerp(0.5f, 0.18f, edgeFade);
            sr.color = new Color(1f, 1f, 1f, alpha);
            sr.sortingOrder = 25;
        }
    }

    private static Sprite CreateUnitSprite()
    {
        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }
}
