using UnityEngine;

// A collectible coin that floats up and down. Touching it gives bonus points,
// plays a sound and removes the coin.
[RequireComponent(typeof(CircleCollider2D))]
public class Coin : MonoBehaviour
{
    [SerializeField] int points = 5;
    [SerializeField] AudioClip collectSound;
    [SerializeField] float bobHeight = 0.15f;
    [SerializeField] float bobSpeed = 3f;

    Vector3 startPosition;

    void Start()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
        startPosition = transform.localPosition;
    }

    void Update()
    {
        transform.localPosition = startPosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;

        GameManager.Instance.AddCoinPoints(points);
        // PlayClipAtPoint creates a temporary audio source, so the sound keeps playing after the coin is destroyed.
        if (collectSound != null) AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);
        Destroy(gameObject);
    }
}
