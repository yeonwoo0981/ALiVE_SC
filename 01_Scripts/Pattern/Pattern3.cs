using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern3 : System.Pattern
    {
        [SerializeField] private float durationSeconds = 4.5f;
        [SerializeField] private int rows = 7;
        [SerializeField] private float rowSpacing = 0.6f;
        [SerializeField] private float waveInterval = 0.8f;
        [SerializeField] private float bulletSpeed = 3.0f;
        [SerializeField] private float autoReturn = 5f;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var bulletPrefab = patternPrefabs[0];

            float safeRow = Random.Range(0, rows);
            float elapsed = 0f;

            while (elapsed < durationSeconds && IsPlaying)
            {
                SpawnSideWave(-1, bulletPrefab, safeRow);
                yield return WaitForSecondsRealtimeSafe(waveInterval);
                elapsed += waveInterval;
                if (!IsPlaying) yield break;

                SpawnSideWave(1, bulletPrefab, safeRow);
                yield return WaitForSecondsRealtimeSafe(waveInterval);
                elapsed += waveInterval;
            }
        }

        void SpawnSideWave(int side, GameObject prefab, float safeRow)
        {
            for (int r = 0; r < rows; r++)
            {
                if (Mathf.Approximately(r, safeRow)) continue;
                Vector3 spawnPos = origin.position + Vector3.up * ((r - rows / 2f) * rowSpacing) + Vector3.right * (side * 6f);
                Vector3 dir = (origin.position + Vector3.up * ((r - rows / 2f) * rowSpacing) - spawnPos).normalized;
                var rot = Quaternion.LookRotation(Vector3.forward, dir);
                var go = SpawnBullet(prefab, spawnPos, rot, autoReturn);
                PatternUtils.ConfigureBullet(go, dir, bulletSpeed);
            }
        }

        IEnumerator WaitForSecondsRealtimeSafe(float t)
        {
            float timer = 0f;
            while (timer < t && IsPlaying)
            {
                timer += Time.deltaTime;
                yield return null;
            }
        }
    }
}