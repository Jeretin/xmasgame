using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float smoothing = 4f; // lower = slower and softer
    [SerializeField] float maxAngle = 80f; // max turn away from the starting pose

    Quaternion restLocalRotation;
    Quaternion currentRotation;
    bool started;

    void Awake()
    {
        restLocalRotation = transform.localRotation;
    }

    void LateUpdate()
    {
        Vector3 direction = player.position - transform.position;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion parentRot = transform.parent.rotation;

        // Target in local space, limited to maxAngle from the rest pose
        Quaternion target = Quaternion.LookRotation(direction);
        Quaternion localTarget = Quaternion.Inverse(parentRot) * target;
        localTarget = Quaternion.RotateTowards(restLocalRotation, localTarget, maxAngle);
        target = parentRot * localTarget;

        if (!started)
        {
            currentRotation = transform.rotation;
            started = true;
        }

        float t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        currentRotation = Quaternion.Slerp(currentRotation, target, t);

        transform.rotation = currentRotation;
    }
}