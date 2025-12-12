using System.Collections;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Pattern
{
    public class Pattern6 : System.Pattern
    {
        [SerializeField] private int clusterCount = 8;
        [SerializeField] private float initialSpeed = 1.5f;
        [SerializeField] private float durationSeconds = 4f;
        [SerializeField] private float intervalBetweenClusters = 0.45f;
        [SerializeField] private float autoReturn = 5f;

        protected override IEnumerator PatternRoutine()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) yield break;
            var prefab = patternPrefabs[0];

            float elapsed = 0f;
            while (elapsed < durationSeconds && IsPlaying)
            {
                for (int i = 0; i < clusterCount && IsPlaying; i++)
                {
                    float angle = Random.Range(0f, 360f);
                    var dir = Quaternion.Euler(0, 0, angle) * Vector3.up;
                    var rot = Quaternion.LookRotation(Vector3.forward, dir);
                    var go = SpawnBullet(prefab, origin.position, rot, autoReturn);
                    PatternUtils.ConfigureBullet(go, dir, initialSpeed);
                }

                float wait = intervalBetweenClusters;
                float t = 0f;
                while (t < wait && IsPlaying)
                {
                    t += Time.deltaTime;
                    yield return null;
                }

                elapsed += wait;
            }
        }
    }
}