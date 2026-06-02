using UnityEngine;

public class Projectile : MonoBehaviour
{
    public ElementType elementType;
    [SerializeField] private float maxRange = 8f;
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 5f;

    private Vector2 direction;
    private Vector2 startPosition;
    private Rigidbody2D rb;

    public void Launch(Vector2 dir, ElementType element)
    {
        direction = dir.normalized;
        elementType = element;
        startPosition = transform.position;

        rb = GetComponent<Rigidbody2D>();

        // Set velocity to make it move
        rb.linearVelocity = direction * speed;
        rb.gravityScale = 0; // No gravity

        Debug.Log($"Projectile launched: {element} in direction {direction}");

        // Rotate to face direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        // Destroy after 5 seconds
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        float distanceTravelled = Vector2.Distance(startPosition, transform.position);

        if (distanceTravelled >= maxRange)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ProjectileBlocker projectileBlocker = collision.GetComponentInParent<ProjectileBlocker>();
        if (projectileBlocker != null)
        {
            Destroy(gameObject);
            return;
        }

        ElementalSwitch elementalSwitch = collision.GetComponentInParent<ElementalSwitch>();
        if (elementalSwitch != null)
        {
            elementalSwitch.TryActivateWith(elementType);
            Destroy(gameObject);
            return;
        }

        ElementalSequenceLock sequenceLock = collision.GetComponentInParent<ElementalSequenceLock>();
        if (sequenceLock != null)
        {
            sequenceLock.TryAdvanceWith(elementType);
            Destroy(gameObject);
            return;
        }

        ElementalObstacle obstacle = collision.GetComponentInParent<ElementalObstacle>();
        if (obstacle != null)
        {
            obstacle.TryDestroyWith(elementType);
            Destroy(gameObject);
            return;
        }

        PuzzleGate gate = collision.GetComponentInParent<PuzzleGate>();
        if (gate != null && !gate.IsOpen)
        {
            Destroy(gameObject);
            return;
        }

        Monument monument = collision.GetComponent<Monument>();
        if (monument != null)
        {
            Debug.Log($"Hit monument! Casting {elementType}");
            monument.Activate(elementType);
            Destroy(gameObject);
        }
    }
}
