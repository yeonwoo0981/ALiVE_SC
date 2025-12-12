using UnityEngine;

namespace _01_Scripts.Enemy.Bullets
{
    public class Bullet2 : Bullet
    {
        [SerializeField] private float forwardSpeed = 4f;
        [SerializeField] private float amplitude = 0.8f;
        [SerializeField] private float frequency = 5f;
        [SerializeField] private float lifeTime = 6f;

        private float _t = 0f;
        private Vector3 _startPos;
        private Vector3 _forwardDir;
        private Vector3 _rightDir;

        protected override void Awake()
        {
            base.Awake();
            _startPos = transform.position;
            _forwardDir = transform.up.normalized;
            _rightDir = Vector3.Cross(_forwardDir, Vector3.forward).normalized;
            if (Rb != null) Rb.linearVelocity = _forwardDir * forwardSpeed;
        }

        protected override void FixedUpdate()
        {
            _t += Time.fixedDeltaTime;
            
            Vector2 baseMove = _forwardDir * (forwardSpeed * Time.fixedDeltaTime);
            float offset = Mathf.Sin(_t * frequency) * amplitude;
            Vector2 lateral = _rightDir * offset;
            
            if (Rb != null)
            {
                Vector2 newPos = (Vector2)transform.position + baseMove + lateral * Time.fixedDeltaTime;
                Rb.MovePosition(newPos);
                Rb.linearVelocity = _forwardDir * forwardSpeed;
            }
            else
            {
                transform.position += (Vector3)baseMove + (Vector3)lateral * Time.fixedDeltaTime;
            }

            if (_t > lifeTime) Destroy(gameObject);
        }
    }
}