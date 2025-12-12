using UnityEngine;

namespace _01_Scripts.Enemy.Bullets
{
    public abstract class Bullet : MonoBehaviour
    {
        protected Rigidbody2D Rb;
        [field:SerializeField] public float Speed { get; set; }
        protected Player.Player Player;

        protected virtual void Awake()
        {
            Player = _01_Scripts.Player.Player.Instance;
            Rb = GetComponent<Rigidbody2D>();
        }
        
        protected virtual void FixedUpdate()
        {
            Rb.linearVelocity = transform.up * Speed;
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Destroy(gameObject);
                Player.HealthCompo.Damage(6);
            }
            else
                Destroy(gameObject);
        }
    }
}
