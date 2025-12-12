using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern5 : System.Pattern
    {
        [SerializeField] private float durationSeconds = 5f;
        [SerializeField] private float spawnRate = 0.12f;
        [SerializeField] private int columns = 12;
        [SerializeField] private float bulletSpeed = 3.5f;
        [SerializeField] private float autoReturn = 5f;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var prefab = patternPrefabs[0];

            Camera cam = Camera.main;
            if (cam == null) yield break;

            float elapsed = 0f;
            while (elapsed < durationSeconds && IsPlaying)
            {
                for (int c = 0; c < columns && IsPlaying; c++)
                {
                    float vx = (c + 0.5f) / columns;
                    Vector3 wposTop = cam.ViewportToWorldPoint(new Vector3(vx, 1.05f, cam.nearClipPlane));
                    Vector3 dirDown = Vector3.down;
                    var go = SpawnBullet(prefab, new Vector3(wposTop.x, wposTop.y, 0), Quaternion.identity, autoReturn);
                    PatternUtils.ConfigureBullet(go, dirDown, bulletSpeed);
                }

                for (int c = 0; c < columns && IsPlaying; c++)
                {
                    float vx = (c + 0.5f) / columns;
                    Vector3 wPosBot = cam.ViewportToWorldPoint(new Vector3(vx, -0.05f, cam.nearClipPlane));
                    Vector3 dirUp = Vector3.up;
                    var go = SpawnBullet(prefab, new Vector3(wPosBot.x, wPosBot.y, 0), Quaternion.identity, autoReturn);
                    PatternUtils.ConfigureBullet(go, dirUp, bulletSpeed);
                }

                for (int r = 0; r < columns && IsPlaying; r++)
                {
                    float vy = (r + 0.5f) / columns;
                    Vector3 wposLeft = cam.ViewportToWorldPoint(new Vector3(-0.05f, vy, cam.nearClipPlane));
                    Vector3 dirRight = Vector3.right;
                    var go = SpawnBullet(prefab, new Vector3(wposLeft.x, wposLeft.y, 0), Quaternion.identity, autoReturn);
                    PatternUtils.ConfigureBullet(go, dirRight, bulletSpeed);
                }

                for (int r = 0; r < columns && IsPlaying; r++)
                {
                    float vy = (r + 0.5f) / columns;
                    Vector3 wposRight = cam.ViewportToWorldPoint(new Vector3(1.05f, vy, cam.nearClipPlane));
                    Vector3 dirLeft = Vector3.left;
                    var go = SpawnBullet(prefab, new Vector3(wposRight.x, wposRight.y, 0), Quaternion.identity, autoReturn);
                    PatternUtils.ConfigureBullet(go, dirLeft, bulletSpeed);
                }

                float timer = 0f;
                while (timer < spawnRate && IsPlaying)
                {
                    timer += Time.deltaTime;
                    yield return null;
                }

                elapsed += spawnRate;
            }
        }
    }
}