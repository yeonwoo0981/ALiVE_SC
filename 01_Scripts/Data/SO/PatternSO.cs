using UnityEngine;

namespace _01_Scripts.Data.SO
{
    [CreateAssetMenu(fileName = "PatternSO", menuName = "SO/PatternSO")]
    public class PatternSO : ScriptableObject
    {
        [SerializeField] private GameObject patternPrefab;
        [SerializeField] private int sum = 1; // 난이도 조정용(Dragon 아님)

        public GameObject PatternPrefab => patternPrefab;
        public int Sum => sum;
        
        public int GetSumPattern(int value)
        {
            return value;
        }
    }
}