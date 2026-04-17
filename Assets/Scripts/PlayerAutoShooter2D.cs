using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using System.Collections;

[RequireComponent(typeof(PlayerMovement2D))]
public class PlayerAutoShooter2D : MonoBehaviour
{
    public enum WeaponMode
    {
        Bow,
        Sword
    }

    [Header("Manual Fire")]
    [SerializeField] private float fireCooldown = 0.35f;
    [SerializeField] private float projectileSpeed = 7f;
    [SerializeField] private float projectileLifeTime = 2.5f;
    [SerializeField] private float projectileDamage = 10f;
    [SerializeField] private float spawnOffset = 0.7f;
    [SerializeField] private string projectileContainerName = "Projectiles";
    [SerializeField] private KeyCode keyboardFireKey = KeyCode.Space;
    [SerializeField] private WeaponMode startingWeapon = WeaponMode.Bow;

    [Header("Sword")]
    [SerializeField] private float swordDamage = 18f;
    [SerializeField] private float swordRange = 2.3f;
    [SerializeField] private float swordArcAngle = 130f;
    [SerializeField] private float swordSlashDuration = 0.14f;
    [SerializeField] private float swordDoubleSlashDelay = 0.05f;

    [Header("Upgrades")]
    [SerializeField] private int levelForDoubleShot = 5;
    [SerializeField] private float doubleShotSpreadAngle = 14f;
    [SerializeField] private float doubleShotSpawnSeparation = 0.28f;

    [Header("Pickup Upgrades")]
    [SerializeField] private int extraArrowsFromPickups = 0;
    [SerializeField] private bool hasPortalKey = false;

    private float nextFireTime;
    private Camera cachedCamera;
    private Transform projectileContainer;
    private Vector2 lastAimDirection = Vector2.right;
    private PlayerStats playerStats;
    private WeaponMode currentWeapon;

    private void Start()
    {
        cachedCamera = Camera.main;
        nextFireTime = 0f;
        projectileContainer = FindOrCreateProjectileContainer();
        playerStats = GetComponent<PlayerStats>();
        currentWeapon = startingWeapon;

        if (RunProgress2D.SavedExtraArrows > 0)
        {
            extraArrowsFromPickups = Mathf.Max(extraArrowsFromPickups, RunProgress2D.SavedExtraArrows);
        }
    }

    public void SetWeaponMode(WeaponMode weaponMode)
    {
        currentWeapon = weaponMode;
    }

    public void AddExtraArrows(int amount)
    {
        if (amount <= 0) return;
        extraArrowsFromPickups += amount;
    }

    public int ExtraArrowsFromPickups => extraArrowsFromPickups;

    public bool HasPortalKey => hasPortalKey;
    public WeaponMode CurrentWeaponMode => currentWeapon;

    public void GivePortalKey()
    {
        hasPortalKey = true;
    }

    private void Update()
    {
        if (IsFirePressed() && Time.time >= nextFireTime)
        {
            FireArrow();
            nextFireTime = Time.time + Mathf.Max(0.05f, fireCooldown);
        }
    }

    private void FireArrow()
    {
        if (cachedCamera == null)
        {
            cachedCamera = Camera.main;
            if (cachedCamera == null) return;
        }

        Vector2 direction = GetAimDirection();

        if (currentWeapon == WeaponMode.Sword)
        {
            bool useDoubleSlash = playerStats != null && playerStats.Level >= levelForDoubleShot;
            if (useDoubleSlash)
            {
                StartCoroutine(FireSwordDoubleSlash(direction));
            }
            else
            {
                FireSwordSwing(direction);
            }
            return;
        }

        bool useDoubleShot = playerStats != null && playerStats.Level >= levelForDoubleShot;
        int totalArrows = 1 + extraArrowsFromPickups + (useDoubleShot ? 1 : 0);
        if (totalArrows <= 1)
        {
            FireSingleArrow(direction, Vector3.zero);
            return;
        }

        if (totalArrows == 2)
        {
            Vector2 dirA = Rotate(direction, -doubleShotSpreadAngle * 0.5f);
            Vector2 dirB = Rotate(direction, doubleShotSpreadAngle * 0.5f);

            Vector2 perp = new Vector2(-direction.y, direction.x).normalized;
            Vector3 offsetA = (Vector3)(perp * (doubleShotSpawnSeparation * 0.5f));
            Vector3 offsetB = (Vector3)(-perp * (doubleShotSpawnSeparation * 0.5f));

            FireSingleArrow(dirA, offsetA);
            FireSingleArrow(dirB, offsetB);
        }
        else
        {
            float totalSpread = doubleShotSpreadAngle * (totalArrows - 1);
            Vector2 perp = new Vector2(-direction.y, direction.x).normalized;

            for (int i = 0; i < totalArrows; i++)
            {
                float t = totalArrows == 1 ? 0f : i / (float)(totalArrows - 1);
                float angleOffset = Mathf.Lerp(-totalSpread * 0.5f, totalSpread * 0.5f, t);
                Vector2 dir = Rotate(direction, angleOffset);

                float lateral = Mathf.Lerp(-doubleShotSpawnSeparation, doubleShotSpawnSeparation, t);
                Vector3 spawnLateral = (Vector3)(perp * lateral);
                FireSingleArrow(dir, spawnLateral);
            }
        }
    }

    private void FireSwordSwing(Vector2 direction)
    {
        GameObject slash = new GameObject("SwordSlash");
        slash.transform.position = transform.position;

        SwordSlash2D slashScript = slash.AddComponent<SwordSlash2D>();
        slashScript.Initialize(
            owner: gameObject,
            facingDirection: direction,
            damage: swordDamage,
            range: swordRange,
            arcAngle: swordArcAngle,
            duration: swordSlashDuration
        );
    }

    private IEnumerator FireSwordDoubleSlash(Vector2 direction)
    {
        FireSwordSwing(direction);

        float delay = Mathf.Max(0.01f, swordDoubleSlashDelay);
        yield return new WaitForSeconds(delay);

        FireSwordSwing(direction);
    }

    private void FireSingleArrow(Vector2 direction, Vector3 lateralOffset)
    {
        Vector3 spawnPos = transform.position + (Vector3)(direction * spawnOffset) + lateralOffset;

        GameObject arrow = new GameObject("ArrowProjectile");
        if (projectileContainer != null)
        {
            arrow.transform.SetParent(projectileContainer);
        }
        arrow.transform.position = spawnPos;

        ArrowProjectile2D projectile = arrow.AddComponent<ArrowProjectile2D>();
        if (projectile == null)
        {
            Debug.LogError("PlayerAutoShooter2D: Failed to add ArrowProjectile2D component.");
            Destroy(arrow);
            return;
        }

        projectile.Initialize(direction, projectileSpeed, projectileLifeTime, projectileDamage, gameObject);
    }

    private Vector2 Rotate(Vector2 v, float angleDeg)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos).normalized;
    }

    private Vector2 GetAimDirection()
    {
        if (cachedCamera == null)
        {
            return lastAimDirection;
        }

        Vector3 mouseScreen = GetMouseScreenPosition();
        Vector3 viewport = cachedCamera.ScreenToViewportPoint(mouseScreen);
        bool mouseIsInGameView = viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;

        if (mouseIsInGameView)
        {
            float cameraDistance = Mathf.Abs(cachedCamera.transform.position.z - transform.position.z);
            Vector3 mouseWorld = cachedCamera.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, cameraDistance));
            Vector2 dir = (mouseWorld - transform.position);

            if (dir.sqrMagnitude > 0.0001f)
            {
                lastAimDirection = dir.normalized;
            }
        }

        return lastAimDirection;
    }

    private Transform FindOrCreateProjectileContainer()
    {
        GameObject existing = GameObject.Find(projectileContainerName);
        if (existing != null)
        {
            return existing.transform;
        }

        GameObject container = new GameObject(projectileContainerName);
        return container.transform;
    }

    private Vector3 GetMouseScreenPosition()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            Vector2 pos = Mouse.current.position.ReadValue();
            return new Vector3(pos.x, pos.y, 0f);
        }
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.mousePosition;
#else
        return Vector3.zero;
#endif
#else
        return Input.mousePosition;
#endif
    }

    private bool IsFirePressed()
    {
#if ENABLE_INPUT_SYSTEM
        bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool keyPressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        return mousePressed || keyPressed;
#else
        return Input.GetMouseButtonDown(0) || Input.GetKeyDown(keyboardFireKey);
#endif
    }
}
