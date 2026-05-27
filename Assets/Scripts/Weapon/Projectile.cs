using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector2 direction;
    private int damage;
    private float speed;

    public void Init(Vector2 direction, float damage, float speed)
    {
        this.direction = direction.normalized;
        this.damage = Mathf.RoundToInt(damage);
        this.speed = speed;
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
