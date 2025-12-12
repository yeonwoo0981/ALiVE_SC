using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _01_Scripts.System
{
    public abstract class Pattern : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] protected GameObject[] patternPrefabs;

        [Header("Common Settings")]
        [Tooltip("한 번 스폰 후 대기 시간(초)")]
        [SerializeField][Range(0.01f, 2f)] protected float spawnInterval = 0.1f;
        [Tooltip("패턴 재생 시간(0이면 수동 Stop 까지)")]
        [SerializeField] protected float duration;
        [Tooltip("패턴을 끝나면 자동으로 반복할지")]
        [SerializeField] protected bool loop;
        [Tooltip("풀에 미리 생성할 오브젝트 수")]
        [SerializeField][Range(0, 1000)] protected int poolPrewarm = 50;

        [Header("References")]
        [SerializeField] protected Transform origin;

        public event Action OnPatternComplete;
        public event Action OnPatternStart;

        protected bool IsPlaying;
        protected Coroutine RunningCoroutine;
        protected readonly Queue<GameObject> Pool = new Queue<GameObject>();

        protected virtual void Awake()
        {
            if (origin == null) origin = transform;
            PrewarmPool();
        }

        protected virtual void PrewarmPool()
        {
            if (patternPrefabs == null || patternPrefabs.Length == 0) return;
            for (int i = 0; i < poolPrewarm; i++)
            {
                var go = Instantiate(patternPrefabs[0], transform);
                go.SetActive(false);
                Pool.Enqueue(go);
            }
        }

        protected GameObject GetFromPool(GameObject prefab)
        {
            while (Pool.Count > 0)
            {
                var g = Pool.Dequeue();
                if (g == null) continue;
                g.SetActive(true);
                return g;
            }
            var inst = Instantiate(prefab, transform);
            return inst;
        }

        protected void ReturnToPool(GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            go.transform.SetParent(transform);
            Pool.Enqueue(go);
        }
        
        public virtual void Play()
        {
            if (IsPlaying) return;
            IsPlaying = true;
            RunningCoroutine = StartCoroutine(PlayWrapper());
            OnPatternStart?.Invoke();
        }

        public virtual void Stop()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            if (RunningCoroutine != null) StopCoroutine(RunningCoroutine);
            RunningCoroutine = null;
            OnPatternComplete?.Invoke();
        }

        IEnumerator PlayWrapper()
        {
            do
            {
                yield return StartCoroutine(PatternRoutine());
                if (duration > 0f)
                {
                }
            } while (loop && IsPlaying);

            IsPlaying = false;
            OnPatternComplete?.Invoke();
        }

        protected abstract IEnumerator PatternRoutine();
        
        protected GameObject SpawnBullet(GameObject prefab, Vector3 pos, Quaternion rot, float autoReturnAfter = 5f)
        {
            if (prefab == null) return null;
            var bullet = GetFromPool(prefab);
            bullet.transform.position = pos;
            bullet.transform.rotation = rot;
            bullet.SetActive(true);
            if (autoReturnAfter > 0f)
            {
                StartCoroutine(AutoReturn(bullet, autoReturnAfter));
            }
            return bullet;
        }

        IEnumerator AutoReturn(GameObject g, float after)
        {
            yield return new WaitForSeconds(after);
            ReturnToPool(g);
        }
    }
}
