using System.Collections;
using _01_Scripts.Enemy.Any;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern10 : System.Pattern
    {
       [SerializeField] private float telegraphTime = 0.9f;
        [SerializeField] private float sweepTime = 2.0f;
        [SerializeField] private float sweepAngle = 120f;
        [SerializeField] private int beamSegments = 20;
        [SerializeField] private float beamLength = 20f;
        [SerializeField] private float autoReturn = 0.5f;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;

            GameObject laserPrefab = patternPrefabs.Length > 2 ? patternPrefabs[2] : null;
            var bulletPrefab = patternPrefabs[0];

            float t = 0f;
            while (t < telegraphTime && IsPlaying)
            {
                t += Time.deltaTime;
                yield return null;
            }
            if (!IsPlaying) yield break;

            float half = sweepAngle / 2f;
            float startAngle = -half;
            float endAngle = half;
            float elapsed = 0f;

            if (laserPrefab != null)
            {
                var laserGo = SpawnBullet(laserPrefab, origin.position, Quaternion.identity, autoReturn);
                var laser = laserGo.GetComponent<Laser>();
                if (laser != null)
                {
                    while (elapsed < sweepTime && IsPlaying)
                    {
                        float ratio = elapsed / sweepTime;
                        float angle = Mathf.Lerp(startAngle, endAngle, ratio);
                        laser.transform.position = origin.position;
                        laser.transform.rotation = Quaternion.Euler(0, 0, angle);
                        elapsed += Time.deltaTime;
                        yield return null;
                    }
                }
                else
                {
                    while (elapsed < sweepTime && IsPlaying)
                    {
                        float ratio = elapsed / sweepTime;
                        float angle = Mathf.Lerp(startAngle, endAngle, ratio);
                        for (int s = 0; s < beamSegments; s++)
                        {
                            float segT = s / (float)beamSegments;
                            Vector3 dir = Quaternion.Euler(0, 0, angle) * Vector3.up;
                            Vector3 pos = origin.position + dir * (segT * beamLength);
                            var go = SpawnBullet(bulletPrefab, pos, Quaternion.LookRotation(Vector3.forward, dir), autoReturn);
                            PatternUtils.ConfigureBullet(go, dir, 0f); // 정적 VFX용으로 속도 0
                        }
                        elapsed += Time.deltaTime;
                        yield return null;
                    }
                }
            }
            else
            {
                while (elapsed < sweepTime && IsPlaying)
                {
                    float ratio = elapsed / sweepTime;
                    float angle = Mathf.Lerp(startAngle, endAngle, ratio);
                    for (int s = 0; s < beamSegments; s++)
                    {
                        float segT = s / (float)beamSegments;
                        Vector3 dir = Quaternion.Euler(0, 0, angle) * Vector3.up;
                        Vector3 pos = origin.position + dir * (segT * beamLength);
                        var go = SpawnBullet(bulletPrefab, pos, Quaternion.LookRotation(Vector3.forward, dir), autoReturn);
                        PatternUtils.ConfigureBullet(go, dir, 0f);
                    }
                    elapsed += Time.deltaTime;
                    yield return null;
                }
            }

            float tt = 0f;
            while (tt < 0.2f && IsPlaying)
            {
                tt += Time.deltaTime;
                yield return null;
            }
        }
    }
}