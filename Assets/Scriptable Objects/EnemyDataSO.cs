using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "ScriptableObjects/EnemyDataSO", order = 1)]
public class EnemyDataSO : ScriptableObject
{
    [Header("Difficulty Settings")]
    [Range(1, 9)] public int _lookaheadDepth = 2;
    [Range(0, 1)] public float _mistakeChance = 0.3f;

    [Header("Enemy Powers")]
    public bool _hasPowers;
    public EnemyPowerSO[] _powerUps;

    [Header("Relic Steal")]
    [SerializeField] public bool _stealsRelics;
    [SerializeField, Min(1)] public int _stealCount = 2;

    [Header("Rewards")]
    [Min(0)] public int _coinReward = 10;
    [Min(0)] public int _healReward = 15;

    [Header("Relic Drop")]
    [SerializeField] public bool _canDropRelic;
    [SerializeField, Range(0f, 1f)] public float _relicDropChance = 0.25f;

    [Header("Boss")]
    [SerializeField] public bool _isFinalBoss;

}
