using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern9 : System.Pattern
    {
       [SerializeField] private float durationSeconds = 4f;
        [SerializeField] private int bulletsPerSpray = 40;
        [SerializeField] private float coneAngle = 90f;
        [SerializeField] private float bulletSpeed = 6f;
        [SerializeField] private float sprayInterval = 0.9f;
        [SerializeField] private float autoReturn = 4f;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var prefab = patternPrefabs[0];

            float elapsed = 0f;
            while (elapsed < durationSeconds && IsPlaying)
            {
                float safeCenter = Random.Range(-coneAngle/2f, coneAngle/2f);
                float safeWidth = 6f;
                float step = coneAngle / bulletsPerSpray;

                Transform player = null;
                var pgo = GameObject.FindWithTag("Player");
                if (pgo != null) player = pgo.transform;
                Vector3 centerDir = player != null ? (player.position - origin.position).normalized : Vector3.down;

                float baseAngle = Vector3.SignedAngle(Vector3.up, centerDir, Vector3.forward);

                for (int i = 0; i < bulletsPerSpray && IsPlaying; i++)
                {
                    float localAngle = -coneAngle / 2f + i * step;
                    float worldAngle = baseAngle + localAngle;
                    if (worldAngle >= safeCenter - safeWidth * 0.5f && worldAngle <= safeCenter + safeWidth * 0.5f) continue;

                    var dir = Quaternion.Euler(0, 0, worldAngle) * Vector3.up;
                    var go = SpawnBullet(prefab, origin.position, Quaternion.LookRotation(Vector3.forward, dir), autoReturn);
                    PatternUtils.ConfigureBullet(go, dir, bulletSpeed);
                }

                float t = 0f;
                while (t < sprayInterval && IsPlaying)
                {
                    t += Time.deltaTime;
                    yield return null;
                }

                elapsed += sprayInterval;
            }
        }
    }
}