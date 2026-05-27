using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected int contactDamage = 1;
    [SerializeField] protected float attackCooldown = 1f;
    [SerializeField] protected string targetTag = "Player";

    protected Rigidbody2D rb;
    protected Health health;
    protected Transform target;

    protected Vector3 initialScale;
    protected bool facingRight = true;

    private float lastAttackTime;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        rb.freezeRotation = true;
        initialScale = transform.localScale;
        facingRight = initialScale.x >= 0f;
    }

    protected virtual void OnEnable()
    {
        health.OnDied += Die;
    }

    protected virtual void OnDisable()
    {
        if (health != null)
        {
            health.OnDied -= Die;
        }
    }

    protected virtual void Start()
    {
        FindTarget();
    }

    protected void FindTarget()
    {
        GameObject targetObject = GameObject.FindGameObjectWithTag(targetTag);
        target = targetObject != null ? targetObject.transform : null;
    }

    protected void MoveHorizontalTowardTarget()
    {
        if (target == null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        float directionX = Mathf.Sign(target.position.x - transform.position.x);
        rb.velocity = new Vector2(directionX * moveSpeed, rb.velocity.y);
        UpdateFacing(directionX);
    }

    protected void MoveTowardTarget()
    {
        if (target == null)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 direction = target.position - transform.position;
        rb.velocity = direction.normalized * moveSpeed;
        UpdateFacing(direction.x);
    }

    protected virtual void TryAttack(GameObject other)
    {
        if (!other.CompareTag(targetTag))
        {
            return;
        }

        if (Time.time - lastAttackTime < attackCooldown)
        {
            return;
        }

        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable == null)
        {
            return;
        }

        lastAttackTime = Time.time;
        damageable.TakeDamage(contactDamage);
    }

    protected virtual void OnCollisionStay2D(Collision2D collision)
    {
        TryAttack(collision.gameObject);
    }

    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        TryAttack(other.gameObject);
    }

    protected void UpdateFacing(float directionX)
    {
        if (directionX > 0f && !facingRight)
        {
            Flip();
        }
        else if (directionX < 0f && facingRight)
        {
            Flip();
        }
    }

    protected void Flip()
    {
        facingRight = !facingRight;
        float direction = facingRight ? 1f : -1f;
        transform.localScale = new Vector3(Mathf.Abs(initialScale.x) * direction, initialScale.y, initialScale.z);
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
