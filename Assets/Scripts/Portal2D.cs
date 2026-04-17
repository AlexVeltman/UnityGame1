using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal2D : MonoBehaviour
{
    [SerializeField] private Color noKeyColor = new Color(0.6f, 0.2f, 1f, 0.9f);
    [SerializeField] private Color readyColor = new Color(0.2f, 1f, 0.8f, 0.95f);

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = noKeyColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerAutoShooter2D shooter = other.GetComponent<PlayerAutoShooter2D>();
        if (shooter == null)
        {
            shooter = other.GetComponentInParent<PlayerAutoShooter2D>();
        }

        if (shooter == null) return;

        if (!shooter.HasPortalKey)
        {
            DamageNumber2D.Spawn(transform.position + Vector3.up * 0.9f, "NEED KEY", new Color(1f, 0.4f, 0.4f, 1f));
            if (sr != null) sr.color = noKeyColor;
            return;
        }

        if (sr != null) sr.color = readyColor;
        DamageNumber2D.Spawn(transform.position + Vector3.up * 1f, "PORTAL OPEN", new Color(0.5f, 1f, 0.9f, 1f));

        RunProgress2D.CurrentLevel = Mathf.Max(1, RunProgress2D.CurrentLevel + 1);
        RunProgress2D.SavedExtraArrows = shooter.ExtraArrowsFromPickups;
        RunProgress2D.SavedWeaponMode = (int)shooter.CurrentWeaponMode;
        RunProgress2D.AutoStartAfterPortal = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
