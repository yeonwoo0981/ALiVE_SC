using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern8 : System.Pattern
    {
        [SerializeField] private float durationSeconds = 4.5f;
        [SerializeField] private int beams = 3;
        [SerializeField] private float beamSpeed = 6f;
        [SerializeField] private float autoReturn = 4f;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var prefab = patternPrefabs[0];

            float elapsed = 0f;
            while (elapsed < durationSeconds && IsPlaying)
            {
                for (int i = 0; i < beams && IsPlaying; i++)
                {
                    float yOffset = (i - beams / 2f) * 1.2f;
                    Vector3 spawnPos = origin.position + Vector3.up * yOffset + Vector3.left * 5f;
                    var rot = Quaternion.LookRotation(Vector3.forward, Vector3.right);
                    var go = SpawnBullet(prefab, spawnPos, rot, autoReturn);
                    PatternUtils.ConfigureBullet(go, Vector3.right, beamSpeed);
                }

                float t = 0f;
                while (t < spawnInterval && IsPlaying)
                {
                    t += Time.deltaTime;
                    yield return null;
                }

                elapsed += spawnInterval;
            }
        }
    }
}