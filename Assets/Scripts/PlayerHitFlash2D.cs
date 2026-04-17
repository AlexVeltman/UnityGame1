using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(PlayerStats))]
public class PlayerHitFlash2D : MonoBehaviour
{
    [SerializeField] private Color flashColor = new Color(1f, 0.2f, 0.2f, 1f);
    [SerializeField] private float flashDuration = 0.12f;

    private SpriteRenderer sr;
    private PlayerStats stats;
    private float lastKnownHealth;
    private Color baseColor;
    private float flashTimer;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        stats = GetComponent<PlayerStats>();
        baseColor = sr.color;
    }

    private void Start()
    {
        if (stats != null)
        {
            lastKnownHealth = stats.CurrentHealth;
        }
    }

    private void Update()
    {
        if (stats == null || sr == null) return;

        float currentHealth = stats.CurrentHealth;
        if (currentHealth < lastKnownHealth)
        {
            TriggerFlash();
        }

        lastKnownHealth = currentHealth;

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                sr.color = baseColor;
            }
        }
    }

    private void TriggerFlash()
    {
        baseColor = sr.color == flashColor ? baseColor : sr.color;
        sr.color = flashColor;
        flashTimer = flashDuration;
    }
}
