using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow Behavior")]
    [Tooltip("How far the player can move from center before camera starts moving (world units).")]
    [SerializeField] private Vector2 deadZone = new Vector2(1.25f, 0.75f);
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private float maxSpeed = 50f;
    [SerializeField] private bool autoFindTarget = true;

    private Vector3 followVelocity;
    private float initialZ;
    private float nextFindTime;

    private void Awake()
    {
        initialZ = transform.position.z;
    }

    private void Start()
    {
        TryFindTarget();

        if (target == null)
        {
            Debug.LogWarning("CameraFollow2D: No target found. Assign your Player Transform in the CameraFollow2D component.");
        }
    }

    private void LateUpdate()
    {
        if (target == null && autoFindTarget && Time.time >= nextFindTime)
        {
            TryFindTarget();
            nextFindTime = Time.time + 0.5f;
        }

        if (target == null) return;

        Vector3 current = transform.position;
        Vector3 desired = current;

        float deltaX = target.position.x - current.x;
        float deltaY = target.position.y - current.y;

        if (Mathf.Abs(deltaX) > deadZone.x)
        {
            desired.x = target.position.x - Mathf.Sign(deltaX) * deadZone.x;
        }

        if (Mathf.Abs(deltaY) > deadZone.y)
        {
            desired.y = target.position.y - Mathf.Sign(deltaY) * deadZone.y;
        }

        desired.z = initialZ;

        transform.position = Vector3.SmoothDamp(
            current,
            desired,
            ref followVelocity,
            smoothTime,
            maxSpeed);
    }

    private void TryFindTarget()
    {
        if (target != null) return;

        GameObject taggedPlayer = GameObject.FindGameObjectWithTag("Player");
        if (taggedPlayer != null)
        {
            target = taggedPlayer.transform;
            return;
        }

        PlayerMovement2D player = FindObjectOfType<PlayerMovement2D>();
        if (player != null)
        {
            target = player.transform;
        }
    }
}
