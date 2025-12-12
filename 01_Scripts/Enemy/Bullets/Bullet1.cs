using UnityEngine;

namespace _01_Scripts.Enemy.Bullets
{
    public class Bullet1 : Bullet
    {
        [SerializeField] private float initialSpeed = 1.5f;
        [SerializeField] private float homingDelay = 0.6f;
        [SerializeField] private float homingStrength = 3.0f;
        [SerializeField] private float lifeTime = 6f;

        private float _timer = 0f;
        private Vector2 _velocity;

        protected override void Awake()
        {
            base.Awake();
            _velocity = transform.up * initialSpeed;
            if (Rb != null) Rb.linearVelocity = _velocity;
        }

        protected override void FixedUpdate()
        {
            _timer += Time.fixedDeltaTime;

            if (_timer < homingDelay)
            {
                if (Rb != null) Rb.linearVelocity = transform.up * initialSpeed;
            }
            else
            {
                if (Player != null && Rb != null)
                {
                    Vector2 toPlayer = (Player.transform.position - transform.position);
                    Vector2 desired = toPlayer.normalized * homingStrength;
                    Rb.linearVelocity = Vector2.Lerp(Rb.linearVelocity, desired, Time.fixedDeltaTime * 6f);
                }
            }
            
            if (_timer > lifeTime)
            {
                Destroy(gameObject);
            }
        }
    }
}