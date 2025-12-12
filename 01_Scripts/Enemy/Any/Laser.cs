using System.Collections;
using UnityEngine;

namespace _01_Scripts.Enemy.Any
{
    public class Laser : MonoBehaviour
    {
        [SerializeField] private float length = 20f;
        [SerializeField] private float width = 0.4f;
        [SerializeField] private float duration = 1.5f;
        [SerializeField] private bool useCollider = true;

        private LineRenderer _lr;
        private BoxCollider2D _boxCol;

        void Awake()
        {
            _lr = GetComponent<LineRenderer>();
            if (useCollider)
            {
                _boxCol = GetComponent<BoxCollider2D>();
                if (_boxCol == null) _boxCol = gameObject.AddComponent<BoxCollider2D>();
                _boxCol.isTrigger = true;
            }
            
            _lr.positionCount = 2;
            _lr.useWorldSpace = true;
        }

        public void Init(float angleDeg, float len, float wid, float dur)
        {
            length = len;
            width = wid;
            duration = dur;
            transform.rotation = Quaternion.Euler(0, 0, angleDeg);
     
            Vector3 start = transform.position;
            Vector3 end = transform.position + transform.up * length;
            _lr.SetPosition(0, start);
            _lr.SetPosition(1, end);
            _lr.startWidth = width;
            _lr.endWidth = width;
            
            if (_boxCol != null)
            {
                _boxCol.offset = new Vector2(0, length * 0.5f);
                _boxCol.size = new Vector2(width, length);
            }
            
            StartCoroutine(Life());
        }

        IEnumerator Life()
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                yield return null;
            }
            Destroy(gameObject);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                var player = _01_Scripts.Player.Player.Instance;
                if (player != null) player.HealthCompo.Damage(10);
            }
        }
    }
}