using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern4 : System.Pattern
    {
        [SerializeField] private int seriesCount = 3;
        [SerializeField] private float betweenSeries = 0.4f;
        [SerializeField] private float betweenShots = 0.12f;
        [SerializeField] private float spreadAngle = 6f;
        [SerializeField] private float bulletSpeed = 5f;
        [SerializeField] private float autoReturn = 5f;

        private Transform _player;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var prefab = patternPrefabs[0];

            if (_player == null)
            {
                var pgo = GameObject.FindWithTag("Player");
                if (pgo != null) _player = pgo.transform;
            }

            float elapsed = 0f;
            float maxDuration = duration > 0f ? duration : 3f;
            while (elapsed < maxDuration && IsPlaying)
            {
                for (int s = 0; s < seriesCount && IsPlaying; s++)
                {
                    Vector3 targetPos = _player != null ? _player.position : (origin.position + Vector3.up * 5f);
                    float baseAngle = Vector3.SignedAngle(Vector3.up, (targetPos - origin.position).normalized, Vector3.forward);

                    for (int i = -1; i <= 1; i++)
                    {
                        float angle = baseAngle + i * spreadAngle;
                        var dir = Quaternion.Euler(0, 0, angle) * Vector3.up;
                        var rot = Quaternion.LookRotation(Vector3.forward, dir);
                        var go = SpawnBullet(prefab, origin.position, rot, autoReturn);
                        PatternUtils.ConfigureBullet(go, dir, bulletSpeed);
                    }

                    float t = 0f;
                    while (t < betweenShots && IsPlaying)
                    {
                        t += Time.deltaTime;
                        yield return null;
                    }
                }

                float tt = 0f;
                while (tt < betweenSeries && IsPlaying)
                {
                    tt += Time.deltaTime;
                    yield return null;
                }

                elapsed += seriesCount * betweenShots + betweenSeries;
            }
        }
    }
}