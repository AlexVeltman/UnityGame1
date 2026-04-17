using UnityEngine;

/// <summary>
/// Lightweight ambient snow for 2D scenes.
/// </summary>
public class SnowEffect2D : MonoBehaviour
{
    [SerializeField] private float mapWidth = 90f;
    [SerializeField] private float spawnHeight = 42f;
    [SerializeField] private float particlesPerSecond = 35f;

    private static Material snowMaterial;

    private void Awake()
    {
        EnsureSnowParticles();
    }

    private void EnsureSnowParticles()
    {
        ParticleSystem ps = GetComponentInChildren<ParticleSystem>();
        if (ps == null)
        {
            GameObject go = new GameObject("SnowParticles");
            go.transform.SetParent(transform);
            ps = go.AddComponent<ParticleSystem>();
        }

        // Emit from a horizontal line near top of map.
        ps.transform.localPosition = new Vector3(0f, spawnHeight, 0f);

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 11f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);
        main.startColor = new Color(1f, 1f, 1f, 0.9f);
        main.maxParticles = 800;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0f;

        var emission = ps.emission;
        emission.rateOverTime = particlesPerSecond;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(mapWidth, 0.01f, 1f);

        // Disable velocity-over-lifetime to avoid curve-mode mismatch on reused particle systems.
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = false;

        var force = ps.forceOverLifetime;
        force.enabled = true;
        force.space = ParticleSystemSimulationSpace.World;
        force.x = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
        force.y = new ParticleSystem.MinMaxCurve(-0.95f, -0.65f);
        force.z = new ParticleSystem.MinMaxCurve(0f);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.25f;
        noise.frequency = 0.25f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = 30;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = GetSnowMaterial();

        if (!ps.isPlaying)
        {
            ps.Play();
        }
    }

    private static Material GetSnowMaterial()
    {
        if (snowMaterial != null)
        {
            return snowMaterial;
        }

        Shader shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");
        }

        snowMaterial = new Material(shader);
        snowMaterial.color = Color.white;
        return snowMaterial;
    }
}
