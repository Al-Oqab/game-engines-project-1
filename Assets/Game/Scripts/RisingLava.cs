using UnityEngine;

// Lava that rises from below and kills the player on touch. It gets faster over
// time, which makes the game progressively harder, and never falls too far
// behind the player, so it stays a threat even after a fast climb.
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class RisingLava : MonoBehaviour
{
    [SerializeField] Transform player;

    [Header("Difficulty")]
    [SerializeField] float startSpeed = 0.4f;
    [Tooltip("Speed gained per second.")]
    [SerializeField] float acceleration = 0.025f;
    [SerializeField] float maxSpeed = 4f;
    [Tooltip("How far the top of the lava may be below the player.")]
    [SerializeField] float maxDistanceBelowPlayer = 4.5f;

    BoxCollider2D lavaCollider;
    float speed;

    void Awake()
    {
        lavaCollider = GetComponent<BoxCollider2D>();
        lavaCollider.isTrigger = true;
        // Kinematic: moved by this script, not pushed around by physics.
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    void Start()
    {
        speed = startSpeed;
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;

        speed = Mathf.Min(speed + acceleration * Time.deltaTime, maxSpeed);
        float newY = transform.position.y + speed * Time.deltaTime;

        // Catch up if the player climbed too far ahead. extents.y is half the lava's height.
        float topOffset = lavaCollider.bounds.extents.y;
        newY = Mathf.Max(newY, player.position.y - maxDistanceBelowPlayer - topOffset);

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController playerController = other.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.Die();
        }
    }
}
