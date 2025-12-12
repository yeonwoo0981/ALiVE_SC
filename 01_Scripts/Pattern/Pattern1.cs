using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern1 : System.Pattern
    {
        [SerializeField] private int bursts = 3;
        [SerializeField] private int bulletsPerBurst = 16;
        [SerializeField] private float betweenBursts = 0.7f;
        [SerializeField] private float bulletSpeed = 3.0f;
        [SerializeField] private float autoReturn = 4f;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var bulletPrefab = patternPrefabs[0];

            for (int b = 0; b < bursts && IsPlaying; b++)
            {
                for (int i = 0; i < bulletsPerBurst; i++)
                {
                    float angle = i * (360f / bulletsPerBurst);
                    var dir = Quaternion.Euler(0, 0, angle) * Vector3.up;
                    var rot = Quaternion.LookRotation(Vector3.forward, dir);
                    var go = SpawnBullet(bulletPrefab, origin.position, rot, autoReturn);
                    PatternUtils.ConfigureBullet(go, dir, bulletSpeed);
                }

                float t = 0f;
                while (t < betweenBursts && IsPlaying)
                {
                    t += Time.deltaTime;
                    yield return null;
                }
            }
        }
    }
}