using System;
using UnityEngine;
using _01_Scripts.System;

namespace _01_Scripts.Enemy
{
    public class Launcher : MonoBehaviour
    {
        [SerializeField] private Transform[] launchPoints;
        
        public System.Pattern SpawnPatternAt(int launchIndex, GameObject patternPrefab, Transform parent = null)
        {
            if (patternPrefab == null)
            {
                Debug.LogWarning("[Launcher] patternPrefab is null");
                return null;
            }

            if (launchPoints == null || launchPoints.Length == 0)
            {
                Debug.LogWarning("[Launcher] launchPoints not set");
                return null;
            }

            int idx = Mathf.Clamp(launchIndex, 0, launchPoints.Length - 1);
            Transform spawnPoint = launchPoints[idx];
            var go = Instantiate(patternPrefab, spawnPoint.position, spawnPoint.rotation, parent != null ? parent : transform);
            System.Pattern pattern = go.GetComponent<System.Pattern>();
            if (pattern == null)
            {
                Debug.LogWarning("[Launcher] Spawned prefab does not contain a Pattern component: " + patternPrefab.name);
            }
            return pattern;
        }
        
        public int LaunchPointCount => (launchPoints != null) ? launchPoints.Length : 0;
    }
}