using System.Collections.Generic;
using _01_Scripts.System;
using UnityEngine;

namespace _01_Scripts.Data.SO
{
    [CreateAssetMenu(fileName = "PatternListSO", menuName = "SO/PatternListSO")]
    public class PatternListSO : ScriptableObject
    {
        // 패턴 넣기
        public List<PatternSO> Patterns = new List<PatternSO>();
    }
}
