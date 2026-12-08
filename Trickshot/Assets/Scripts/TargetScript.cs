
using UnityEngine;

public class TargetScript : MonoBehaviour
{
    public TargetData data;

    private bool hasBeenHit = false;
    private Outline outline;

    private ScoreManager scoreManager;

    private void Awake()
    {
        outline = GetComponent<Outline>();

        if (outline == null)
        {
            outline = gameObject.AddComponent<Outline>();
        }

        outline.enabled = true;
    }

    private void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    public bool TryHit()
    {
        if (hasBeenHit)
            return false;

        hasBeenHit = true;

        outline.enabled = false;

        return true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if another target collided with this one
        TargetScript otherTarget =
            collision.collider.GetComponentInParent<TargetScript>();

        if (otherTarget == null || otherTarget == this)
            return;

        // The other target must have already been hit
        if (!otherTarget.hasBeenHit)
            return;

        // Count this target as hit
        if (!TryHit())
            return;

        if (data == null)
            return;

        // Break glass targets
        if (data.objectType == TargetObjectType.glass)
        {
            Destroy(gameObject);
            return;
        }

        // Award points
        scoreManager.AddScore(data.points);
    }
}
