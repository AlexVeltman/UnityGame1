using UnityEngine;

public class CameraFollowSimple2D : MonoBehaviour
{
    public enum FollowMode
    {
        Smooth,
        ParentToPlayer
    }

    [Header("Setup")]
    [SerializeField] private Transform target;
    [SerializeField] private FollowMode followMode = FollowMode.Smooth;

    [Header("Smooth Follow")]
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Auto Find")]
    [SerializeField] private bool autoFindTarget = true;
    [SerializeField] private float autoFindInterval = 0.5f;

    private float nextFindTime;

    private void Start()
    {
        if (target == null)
        {
            PlayerMovement2D player = FindObjectOfType<PlayerMovement2D>();
            if (player != null)
            {
                target = player.transform;
            }
        }

        if (target == null)
        {
            Debug.LogWarning("CameraFollowSimple2D: No target found. Drag Player into Target field.");
            return;
        }

        if (followMode == FollowMode.ParentToPlayer)
        {
            transform.SetParent(target);
            transform.localPosition = offset;
            transform.localRotation = Quaternion.identity;
        }
    }

    private void LateUpdate()
    {
        if (target == null && autoFindTarget && Time.time >= nextFindTime)
        {
            PlayerMovement2D player = FindObjectOfType<PlayerMovement2D>();
            if (player != null)
            {
                target = player.transform;
            }
            nextFindTime = Time.time + Mathf.Max(0.1f, autoFindInterval);
        }

        if (target == null || followMode != FollowMode.Smooth) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
