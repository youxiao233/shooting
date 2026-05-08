using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Obstacle : MonoBehaviour
{
    [SerializeField] private bool causesDamage;
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private bool blocksMovement = true;

    private Collider2D obstacleCollider;

    public bool CausesDamage => causesDamage;
    public int DamageAmount => damageAmount;
    public bool BlocksMovement => blocksMovement;

    private void Awake()
    {
        obstacleCollider = GetComponent<Collider2D>();
        ApplyColliderMode();
    }

    private void Reset()
    {
        obstacleCollider = GetComponent<Collider2D>();
        ApplyColliderMode();
    }

    private void OnValidate()
    {
        damageAmount = Mathf.Max(0, damageAmount);
        obstacleCollider = GetComponent<Collider2D>();
        ApplyColliderMode();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        if (!causesDamage || damageAmount <= 0)
        {
            return;
        }

        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        damageable?.TakeDamage(damageAmount);
    }

    private void ApplyColliderMode()
    {
        if (obstacleCollider == null)
        {
            return;
        }

        obstacleCollider.isTrigger = !blocksMovement;
    }
}
