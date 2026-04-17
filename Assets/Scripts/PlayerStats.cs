using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public event Action OnDied;
    public event Action<float> OnDamaged;

    [Header("Level")]
    [SerializeField] private int level = 1;
    [SerializeField] private float currentXp = 0f;
    [SerializeField] private float xpToNextLevel = 10f;
    [SerializeField] private float xpGrowthMultiplier = 1.35f;

    [Header("Core Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private int strength = 5;
    [SerializeField] private int agility = 5;

    [Header("Automatic Growth")]
    [Tooltip("How much XP to gain per world unit moved.")]
    [SerializeField] private float xpPerUnitMoved = 0.4f;

    [Header("Growth Per Level")]
    [SerializeField] private float healthPerLevel = 10f;
    [SerializeField] private int strengthPerLevel = 2;
    [SerializeField] private int agilityPerLevel = 1;

    [Header("Debug / Death")]
    [SerializeField] private bool logHealthChanges = true;
    [SerializeField] private bool destroyPlayerOnDeath = true;

    private bool isDead;

    private Vector3 lastPosition;

    public int Level => level;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public int Strength => strength;
    public int Agility => agility;
    public float CurrentXp => currentXp;
    public float XpToNextLevel => xpToNextLevel;

    private void Start()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        lastPosition = transform.position;
    }

    private void Update()
    {
        GainXpFromMovement();
    }

    private void GainXpFromMovement()
    {
        float distanceMoved = Vector3.Distance(transform.position, lastPosition);
        if (distanceMoved > 0f)
        {
            AddExperience(distanceMoved * xpPerUnitMoved);
        }

        lastPosition = transform.position;
    }

    public void AddExperience(float amount)
    {
        if (amount <= 0f) return;

        currentXp += amount;

        while (currentXp >= xpToNextLevel)
        {
            currentXp -= xpToNextLevel;
            LevelUp();
        }
    }

    public void Heal(float amount)
    {
        if (amount <= 0f) return;
        float before = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);

        if (logHealthChanges && !Mathf.Approximately(before, currentHealth))
        {
            Debug.Log($"Player HP: {currentHealth:0}/{maxHealth:0}");
        }
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f) return;
        if (isDead) return;

        float before = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        float taken = Mathf.Max(0f, before - currentHealth);

        if (logHealthChanges && !Mathf.Approximately(before, currentHealth))
        {
            Debug.Log($"Player HP: {currentHealth:0}/{maxHealth:0}");
        }

        if (taken > 0f)
        {
            OnDamaged?.Invoke(taken);
            DamageNumber2D.Spawn(transform.position + Vector3.up * 1.2f, $"-{taken:0}", new Color(1f, 0.35f, 0.35f, 1f));
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void AddStrength(int amount)
    {
        if (amount <= 0) return;
        strength += amount;
    }

    public void AddAgility(int amount)
    {
        if (amount <= 0) return;
        agility += amount;
    }

    private void LevelUp()
    {
        level++;

        maxHealth += healthPerLevel;
        strength += strengthPerLevel;
        agility += agilityPerLevel;

        xpToNextLevel = Mathf.Max(1f, xpToNextLevel * xpGrowthMultiplier);

        Debug.Log($"Level Up! Level {level} | HP {maxHealth} | STR {strength} | AGI {agility}");
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player died.");
        OnDied?.Invoke();

        if (destroyPlayerOnDeath)
        {
            Destroy(gameObject);
        }
    }
}
