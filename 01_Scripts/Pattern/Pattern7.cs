using System.Collections;
using System.Collections.Generic;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern7 : System.Pattern
    {
       [SerializeField] private int turretCount = 6;
        [SerializeField] private float orbitRadius = 2f;
        [SerializeField] private float orbitSpeed = 40f;
        [SerializeField] private float fireEvery = 1.2f;
        [SerializeField] private int burstCount = 3;
        [SerializeField] private float burstInterval = 0.08f;
        [SerializeField] private float bulletSpeed = 4.0f;
        [SerializeField] private float autoReturn = 5f;

        private readonly List<GameObject> _turrets = new List<GameObject>();

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length < 2) yield break;
            var turretPrefab = patternPrefabs[1];
            var bulletPrefab = patternPrefabs[0];

            _turrets.Clear();
            for (int i = 0; i < turretCount; i++)
            {
                float angle = i * (360f / turretCount);
                Vector3 pos = origin.position + (Quaternion.Euler(0, 0, angle) * Vector3.up) * orbitRadius;
                var t = Instantiate(turretPrefab, pos, Quaternion.identity, transform);
                t.SetActive(true);
                _turrets.Add(t);
            }

            float elapsed = 0f;
            while (IsPlaying && (duration <= 0f || elapsed < duration))
            {
                float t0 = 0f;
                while (t0 < fireEvery && IsPlaying)
                {
                    for (int i = 0; i < _turrets.Count; i++)
                    {
                        var tur = _turrets[i];
                        float angle = (Time.time * orbitSpeed) + (i * (360f / turretCount));
                        Vector3 pos = origin.position + (Quaternion.Euler(0, 0, angle) * Vector3.up) * orbitRadius;
                        tur.transform.position = pos;
                        tur.transform.rotation = Quaternion.Euler(0, 0, angle);
                    }
                    t0 += Time.deltaTime;
                    yield return null;
                }

                for (int b = 0; b < burstCount && IsPlaying; b++)
                {
                    foreach (var tur in _turrets)
                    {
                        Vector3 dir = (tur.transform.position - origin.position).normalized;
                        var go = SpawnBullet(bulletPrefab, tur.transform.position, Quaternion.identity, autoReturn);
                        PatternUtils.ConfigureBullet(go, dir, bulletSpeed);
                    }
                    float tt = 0f;
                    while (tt < burstInterval && IsPlaying)
                    {
                        tt += Time.deltaTime;
                        yield return null;
                    }
                }

                elapsed += fireEvery;
            }

            foreach (var tt in _turrets)
            {
                if (tt != null) Destroy(tt);
            }
            _turrets.Clear();
        }
    }
}