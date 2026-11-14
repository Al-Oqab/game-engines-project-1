using UnityEngine;

// Follows a target at a fixed offset, using either SmoothDamp or Lerp easing,
// and can shake for a moment (used when the player dies).
public class CameraFollow : MonoBehaviour
{
    enum FollowMode { SmoothDamp, Lerp }

    [SerializeField] Transform target;
    [SerializeField] FollowMode followMode;

    [Header("SmoothDamp")]
    [SerializeField] float smoothTime = 0.3f;

    [Header("Lerp")]
    [SerializeField] float lerpSpeed;

    Vector3 offset;
    Vector3 velocity;
    // The smoothed follow position without shake, so the shake never disturbs the smoothing.
    Vector3 followPosition;

    float shakeDuration;
    float shakeTimeLeft;
    float shakeStrength;

    void Start()
    {
        // Determine offset based on initial positions
        offset = transform.position - target.position;
        followPosition = transform.position;
    }

    void LateUpdate()
    {
        if (followMode == FollowMode.SmoothDamp)
        {
            followPosition = Vector3.SmoothDamp(followPosition, target.position + offset, ref velocity, smoothTime);
        }
        else if (followMode == FollowMode.Lerp)
        {
            followPosition = Vector3.Lerp(followPosition, target.position + offset, lerpSpeed * Time.deltaTime);
        }

        transform.position = followPosition + GetShakeOffset();
    }

    public void Shake(float duration, float strength)
    {
        shakeDuration = duration;
        shakeTimeLeft = duration;
        shakeStrength = strength;
    }

    // A random offset that gets weaker until the shake time is over.
    Vector3 GetShakeOffset()
    {
        if (shakeTimeLeft <= 0f) return Vector3.zero;

        shakeTimeLeft -= Time.deltaTime;
        float fade = shakeTimeLeft / shakeDuration;
        return Random.insideUnitCircle * shakeStrength * fade;
    }
}
