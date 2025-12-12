using UnityEngine;
using _01_Scripts.Enemy.Bullets;

namespace _01_Scripts.System
{
    public static class PatternUtils
    {
        public static void ConfigureBullet(GameObject bulletGo, Vector2 dir, float speed)
        {
            if (bulletGo == null) return;
            if (dir.sqrMagnitude <= 0.0001f) dir = Vector2.up;
            Quaternion rot = Quaternion.FromToRotation(Vector3.up, dir);
            bulletGo.transform.rotation = rot;
            
            var baseBullet = bulletGo.GetComponent<Bullet>();
            if (baseBullet != null)
            {
                baseBullet.Speed = speed;
            }
            
            var rb = bulletGo.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = dir.normalized * speed;
            }
        }
    }
}