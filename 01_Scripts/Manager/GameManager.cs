using System;
using System.Collections;
using _01_Scripts.Data.SO;
using _01_Scripts.Enemy;
using UnityEngine;

namespace _01_Scripts.Manager
{
    public class GameManager : MonoBehaviour
    {
        [Header("패턴 리스트 (SO)")]
        [SerializeField] private PatternListSO patternListSO;

        [Header("패턴 출현 지점 관리자")]
        [SerializeField] private Launcher launcher;

        [Header("시퀀서 설정")]
        [SerializeField] private float betweenPatternDelay = 0.25f;
        [SerializeField] private bool loopSequence = true;
        [SerializeField] private Transform patternParent;

        private Coroutine _sequenceCoroutine;

        private void Awake()
        {
            if (patternListSO == null) Debug.LogWarning("[GameManager] patternListSO is not assigned.");
            if (launcher == null) Debug.LogWarning("[GameManager] launcher is not assigned.");
            if (patternParent == null) patternParent = this.transform;
        }

        private void Start()
        {
            StartCoroutine(StartSequenceAfterDelay(8f));
        }

        private IEnumerator StartSequenceAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (patternListSO != null && launcher != null)
            {
                _sequenceCoroutine = StartCoroutine(RunPatternSequence());
            }
        }
        
        private IEnumerator RunPatternSequence()
        {
            var patterns = patternListSO.Patterns;
            if (patterns == null || patterns.Count == 0)
            {
                Debug.LogWarning("[GameManager] No Patterns in PatternListSO.");
                yield break;
            }

            int launchIndex = 0;
            do
            {
                for (int i = 0; i < patterns.Count; i++)
                {
                    var pso = patterns[i];
                    if (pso == null)
                    {
                        Debug.LogWarning($"[GameManager] PatternSO at index {i} is null. Skipping.");
                        continue;
                    }

                    GameObject prefab = pso.PatternPrefab;
                    if (prefab == null)
                    {
                        Debug.LogWarning($"[GameManager] PatternSO '{pso.name}' has no PatternPrefab assigned. Skipping.");
                        continue;
                    }
                    
                    if (launcher.LaunchPointCount == 0)
                    {
                        Debug.LogWarning("[GameManager] No launch points available in Launcher.");
                        yield break;
                    }
                    int pointIndex = launchIndex % launcher.LaunchPointCount;
                    
                    var patternInstance = launcher.SpawnPatternAt(pointIndex, prefab, patternParent);
                    if (patternInstance == null)
                    {
                        launchIndex++;
                        yield return new WaitForSeconds(betweenPatternDelay);
                        continue;
                    }
                    
                    bool finished = false;
                    void OnComplete() { finished = true; }
                    patternInstance.OnPatternComplete += OnComplete;
                    
                    try
                    {
                        patternInstance.Play();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"[GameManager] Exception while calling Play on pattern '{prefab.name}': {e}");
                        finished = true;
                    }
                    
                    while (!finished)
                    {
                        yield return null;
                    }
                    
                    patternInstance.OnPatternComplete -= OnComplete;

                    try
                    {
                        if (patternInstance != null && patternInstance.gameObject != null)
                            Destroy(patternInstance.gameObject);
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[GameManager] Failed to destroy pattern instance: {e}");
                    }

                    launchIndex++;

                    float waited = 0f;
                    while (waited < betweenPatternDelay)
                    {
                        waited += Time.deltaTime;
                        yield return null;
                    }
                }
            } while (loopSequence);
        }
        
        public void StopSequence()
        {
            if (_sequenceCoroutine != null)
            {
                StopCoroutine(_sequenceCoroutine);
                _sequenceCoroutine = null;
            }
        }
    }
}
