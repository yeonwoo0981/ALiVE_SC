using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern2 : System.Pattern
    {
        [SerializeField] private float durationSeconds = 5f;
        [SerializeField] private float stepAngle = 8f;
        [SerializeField] private float spawnEvery = 0.06f;
        [SerializeField] private float bulletSpeed = 2.8f;
        [SerializeField] private float autoReturn = 5f;

        private bool _lastDirection = false;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var bulletPrefab = patternPrefabs[0];

            _lastDirection = !_lastDirection;
            int dir = _lastDirection ? 1 : -1;

            float elapsed = 0f;
            float angle = 0f;

            while (elapsed < durationSeconds && IsPlaying)
            {
                var d = Quaternion.Euler(0, 0, angle) * Vector3.up;
                var rot = Quaternion.LookRotation(Vector3.forward, d);
                var go = SpawnBullet(bulletPrefab, origin.position, rot, autoReturn);
                PatternUtils.ConfigureBullet(go, d, bulletSpeed);

                angle += stepAngle * dir;
                elapsed += spawnEvery;

                float t = 0f;
                while (t < spawnEvery && IsPlaying)
                {
                    t += Time.deltaTime;
                    yield return null;
                }
            }
        }
    }
}