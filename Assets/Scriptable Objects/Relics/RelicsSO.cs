using UnityEngine;

public enum RelicTrigger { OnEncounterStart, OnBoardStart, OnBoardEnd, OnPlayerMove, OnPlayerSeamLine }
public enum RelicCondition { Always, PlayerMovesFirst, PlayerMovesSecond, BoardWasDraw, HoldsOppositeCorners, BlockedEnemyLine, PlayerWonPreviousBoard }
public enum RelicEffect { GrantDefense, HealPlayer, DealDamage, GrantStrength, BoostMultiplier }
public enum RelicLimit { Unlimited, OncePerBoard, OncePerBattle }
public enum RelicPassive { None, EnemyAlwaysFirst, PlayerOnlyTile }

[CreateAssetMenu(fileName = "Relic", menuName = "ScriptableObjects/RelicSO", order = 3)]
public class RelicSO : ScriptableObject
{
    public string _displayName;
    [TextArea] public string _description;
    public Sprite _icon;
    [Min(0)] public int _price = 20;

    public RelicLimit _limit = RelicLimit.Unlimited;
    public RelicPassive _passive = RelicPassive.None;
    public RelicTrigger _trigger = RelicTrigger.OnBoardStart;
    public RelicCondition _condition = RelicCondition.Always;
    public RelicEffect _effect = RelicEffect.GrantDefense;
    [Min(1)] public int _amount = 10;
}