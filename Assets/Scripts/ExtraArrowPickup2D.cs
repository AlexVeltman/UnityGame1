using UnityEngine;

public class ExtraArrowPickup2D : MonoBehaviour
{
    [SerializeField] private int arrowReward = 1;
    [SerializeField] private bool destroyOnPickup = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerAutoShooter2D shooter = other.GetComponent<PlayerAutoShooter2D>();
        if (shooter == null)
        {
            shooter = other.GetComponentInParent<PlayerAutoShooter2D>();
        }

        if (shooter == null) return;

        shooter.AddExtraArrows(arrowReward);
        DamageNumber2D.Spawn(transform.position + Vector3.up * 0.8f, $"+{arrowReward} ARROW", new Color(0.7f, 1f, 1f, 1f));

        GameAutoSetup2D setup = FindObjectOfType<GameAutoSetup2D>();
        if (setup != null)
        {
            setup.SpawnKeyPickupAtRandom();
        }

        if (destroyOnPickup)
        {
            Destroy(gameObject);
        }
    }
}
