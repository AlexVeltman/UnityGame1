using UnityEngine;

public class KeyPickup2D : MonoBehaviour
{
    [SerializeField] private bool destroyOnPickup = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerAutoShooter2D shooter = other.GetComponent<PlayerAutoShooter2D>();
        if (shooter == null)
        {
            shooter = other.GetComponentInParent<PlayerAutoShooter2D>();
        }

        if (shooter == null) return;

        shooter.GivePortalKey();
        DamageNumber2D.Spawn(transform.position + Vector3.up * 0.8f, "KEY", new Color(1f, 0.95f, 0.3f, 1f));

        if (destroyOnPickup)
        {
            Destroy(gameObject);
        }
    }
}
