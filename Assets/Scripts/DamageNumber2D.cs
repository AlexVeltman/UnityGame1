using UnityEngine;

public class DamageNumber2D : MonoBehaviour
{
    [SerializeField] private float lifeTime = 0.6f;
    [SerializeField] private float floatSpeed = 1.5f;

    private TextMesh textMesh;
    private Color startColor;
    private float timer;

    public static void Spawn(Vector3 worldPosition, string text, Color color)
    {
        GameObject go = new GameObject("DamageNumber2D");
        go.transform.position = worldPosition;

        DamageNumber2D popup = go.AddComponent<DamageNumber2D>();
        popup.Initialize(text, color);
    }

    private void Initialize(string text, Color color)
    {
        textMesh = gameObject.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.characterSize = 0.12f;
        textMesh.fontSize = 64;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = color;

        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 40;
        }

        startColor = color;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

        float t = Mathf.Clamp01(timer / lifeTime);
        if (textMesh != null)
        {
            Color c = startColor;
            c.a = Mathf.Lerp(startColor.a, 0f, t);
            textMesh.color = c;
        }

        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
