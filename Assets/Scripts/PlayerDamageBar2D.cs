using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerDamageBar2D : MonoBehaviour
{
    [SerializeField] private Vector3 barOffset = new Vector3(0f, 0.95f, 0f);
    [SerializeField] private Vector2 barSize = new Vector2(1.4f, 0.14f);
    [SerializeField] private Color barColor = new Color(1f, 0.2f, 0.2f, 0.95f);

    private static Sprite unitSprite;

    private PlayerStats stats;
    private Transform barRoot;
    private Transform barTransform;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        BuildBarVisual();
    }

    private void LateUpdate()
    {
        if (stats == null || barRoot == null || barTransform == null) return;

        barRoot.position = transform.position + barOffset;

        float healthPct = stats.MaxHealth > 0f ? stats.CurrentHealth / stats.MaxHealth : 0f;
        healthPct = Mathf.Clamp01(healthPct);

        float missingHealth = Mathf.Max(0f, stats.MaxHealth - stats.CurrentHealth);
        bool isAtFullHealth = missingHealth <= 0.01f;
        barRoot.gameObject.SetActive(!isAtFullHealth);

        float width = Mathf.Max(0.001f, barSize.x * healthPct);
        barTransform.localScale = new Vector3(width, barSize.y, 1f);
        barTransform.localPosition = new Vector3((-barSize.x * 0.5f) + (width * 0.5f), 0f, 0f);
    }

    private void BuildBarVisual()
    {
        barRoot = new GameObject("DamageBar").transform;
        barRoot.SetParent(transform);
        barRoot.localPosition = barOffset;

        GameObject bar = CreateBarQuad("Bar", barRoot, barColor, barSize, Vector3.zero, 36);
        barTransform = bar.transform;

        barRoot.gameObject.SetActive(false);
    }

    private static GameObject CreateBarQuad(string name, Transform parent, Color color, Vector2 size, Vector3 localPos, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.localPosition = localPos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetUnitSprite();
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        return go;
    }

    private static Sprite GetUnitSprite()
    {
        if (unitSprite != null)
        {
            return unitSprite;
        }

        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        unitSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        return unitSprite;
    }
}
