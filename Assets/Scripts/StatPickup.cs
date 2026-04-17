using UnityEngine;

public class StatPickup : MonoBehaviour
{
    [Header("Reward")]
    [SerializeField] private float xpReward = 5f;
    [SerializeField] private int strengthReward = 1;
    [SerializeField] private int agilityReward = 1;
    [SerializeField] private float healAmount = 10f;

    [Header("Behavior")]
    [SerializeField] private bool destroyOnPickup = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats == null)
        {
            stats = other.GetComponentInParent<PlayerStats>();
        }

        if (stats == null) return;

        stats.AddExperience(xpReward);
        stats.AddStrength(strengthReward);
        stats.AddAgility(agilityReward);
        stats.Heal(healAmount);

        Debug.Log($"Pickup collected! +{xpReward} XP, +{strengthReward} STR, +{agilityReward} AGI, +{healAmount} HP");

        if (destroyOnPickup)
        {
            Destroy(gameObject);
        }
    }
}
