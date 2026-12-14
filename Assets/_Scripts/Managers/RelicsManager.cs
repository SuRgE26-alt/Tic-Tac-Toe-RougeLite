using System.Collections.Generic;
using UnityEngine;


public class RelicManager : MonoBehaviour
{
    [ContextMenu("Test: Steal 2 relics")]
    void TestSteal()
    {
        List<RelicSO> taken = StealRelics(2);
        Debug.Log($"Stolen: {taken.Count}. Owned now: {_owned.Count}, held by boss: {_stolen.Count}");
    }

    [ContextMenu("Test: Return stolen relics")]
    void TestReturn()
    {
        Debug.Log($"Returned: {ReturnStolenRelics().Count}. Owned now: {_owned.Count}");
    }

    public static RelicManager Instance { get; private set; }

    [SerializeField] private List<RelicSO> _catalog;
    [SerializeField] private List<RelicSO> _testOwned;      // testing only: relics owned from the start

    private readonly List<RelicSO> _owned = new List<RelicSO>();
    private readonly List<RelicSO> _stolen = new List<RelicSO>();
    public IReadOnlyList<RelicSO> Stolen => _stolen;

    private readonly HashSet<RelicSO> _firedThisBoard = new HashSet<RelicSO>();
    private readonly HashSet<RelicSO> _firedThisBattle = new HashSet<RelicSO>();
    private readonly HashSet<RelicSO> _bossFiredThisBoard = new HashSet<RelicSO>();
    private readonly HashSet<RelicSO> _bossFiredThisBattle = new HashSet<RelicSO>();
    public IReadOnlyList<RelicSO> Catalog => _catalog;
    public IReadOnlyList<RelicSO> Owned => _owned;

    public event System.Action OnChanged;

    public bool IsStolen(RelicSO relic)
    {
        return _stolen.Contains(relic);
    }

    bool OwnsOrHolds(RelicSO relic)
    {
        return _owned.Contains(relic) || _stolen.Contains(relic);
    }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        _owned.AddRange(_testOwned);
    }

    public bool Owns(RelicSO relic)
    {
        return _owned.Contains(relic);
    }

    public bool TryPurchase(RelicSO relic)
    {
        if (relic == null || OwnsOrHolds(relic)) return false;
        if (CoinManager.Instance == null || !CoinManager.Instance.TrySpend(relic._price)) return false;

        _owned.Add(relic);
        OnChanged?.Invoke();
        return true;
    }

    public RelicSO GrantRandomUnownedRelic()
    {
        List<RelicSO> pool = new List<RelicSO>();
        foreach (RelicSO relic in _catalog)
        {
            if (relic != null && !OwnsOrHolds(relic) && !pool.Contains(relic))
                pool.Add(relic);
        }

        if (pool.Count == 0) return null;

        RelicSO pick = pool[Random.Range(0, pool.Count)];
        _owned.Add(pick);
        OnChanged?.Invoke();
        return pick;
    }

    public void Fire(RelicTrigger trigger, RelicContext ctx, bool forBoss = false)
    {
        List<RelicSO> holder = forBoss ? _stolen : _owned;
        HashSet<RelicSO> board = forBoss ? _bossFiredThisBoard : _firedThisBoard;
        HashSet<RelicSO> battle = forBoss ? _bossFiredThisBattle : _firedThisBattle;

        foreach (RelicSO relic in holder)
        {
            if (relic._passive != RelicPassive.None || relic._trigger != trigger) continue;
            if (!ConditionMet(relic._condition, ctx)) continue;
            if (!TryUseLimit(relic, board, battle)) continue;

            if (forBoss) Debug.Log($"Boss uses stolen relic: {relic._displayName}");
            Apply(relic, ctx);
        }
    }

    bool TryUseLimit(RelicSO relic, HashSet<RelicSO> board, HashSet<RelicSO> battle)
    {
        switch (relic._limit)
        {
            case RelicLimit.OncePerBoard: return board.Add(relic);
            case RelicLimit.OncePerBattle: return battle.Add(relic);
            default: return true;
        }
    }

    public bool HasPassive(RelicPassive passive)
    {
        foreach (RelicSO relic in _owned)
            if (relic._passive == passive) return true;
        return false;
    }

    public void ResetBoardLimits()
    {
        _firedThisBoard.Clear();
    }

    public void ResetBattleLimits()
    {
        _firedThisBattle.Clear();
    }

    bool ConditionMet(RelicCondition condition, RelicContext ctx)
    {
        string p = ctx._playerSide;

        switch (condition)
        {

            case RelicCondition.PlayerMovesFirst: return ctx._playerMovesFirst;
            case RelicCondition.PlayerMovesSecond: return !ctx._playerMovesFirst;
            case RelicCondition.BoardWasDraw: return ctx._boardResult == BoardResult.Draw;
            case RelicCondition.PlayerWonPreviousBoard: return ctx._previousResult == BoardResult.PlayerWon;
            case RelicCondition.HoldsOppositeCorners:
                return (ctx._board[0] == p && ctx._board[8] == p) || (ctx._board[2] == p && ctx._board[6] == p);
            case RelicCondition.BlockedEnemyLine:
                return BlockedEnemyLine(ctx);
            default: return true;
        }
    }

    bool BlockedEnemyLine(RelicContext ctx)
    {
        if (ctx._lastCell < 0) return false;

        foreach (int[] line in GameController.WinPatterns)
        {
            int others = 0;
            bool containsCell = false;

            foreach (int cell in line)
            {
                if (cell == ctx._lastCell) containsCell = true;
                else if (ctx._board[cell] == ctx._enemySide) others++;
            }

            if (containsCell && others == 2) return true;
        }
        return false;
    }

    public List<RelicSO> StealRelics(int count)
    {
        List<RelicSO> candidates = new List<RelicSO>();
        foreach (RelicSO relic in _owned)
        {
            if (relic._passive == RelicPassive.None) candidates.Add(relic);
        }

        List<RelicSO> taken = new List<RelicSO>();
        while (taken.Count < count && candidates.Count > 0)
        {
            int index = Random.Range(0, candidates.Count);
            RelicSO relic = candidates[index];
            candidates.RemoveAt(index);

            _owned.Remove(relic);
            _stolen.Add(relic);
            taken.Add(relic);
        }

        if (taken.Count > 0) OnChanged?.Invoke();
        return taken;
    }

    public List<RelicSO> ReturnStolenRelics()
    {
        List<RelicSO> returned = new List<RelicSO>(_stolen);
        _owned.AddRange(_stolen);
        _stolen.Clear();

        if (returned.Count > 0) OnChanged?.Invoke();
        return returned;
    }

    public List<RelicSO> RollShopStock(int count)
    {
        List<RelicSO> available = new List<RelicSO>();
        foreach (RelicSO relic in _catalog)
        {
            if (relic != null && !OwnsOrHolds(relic) && !available.Contains(relic))
                available.Add(relic);
        }

        List<RelicSO> stock = new List<RelicSO>();
        while (stock.Count < count && available.Count > 0)
        {
            int index = Random.Range(0, available.Count);
            stock.Add(available[index]);
            available.RemoveAt(index);
        }

        return stock;
    }

    void Apply(RelicSO relic, RelicContext ctx)
    {
        switch (relic._effect)
        {
            case RelicEffect.GrantDefense:
                ctx._player.AddDefense(relic._amount);
                break;
            case RelicEffect.HealPlayer:
                ctx._player.Heal(relic._amount);
                break;
            case RelicEffect.DealDamage:
                ctx._enemy.TakeDamage(relic._amount);
                break;
            case RelicEffect.GrantStrength:
                ctx._player.AddStrength(relic._amount);
                break;
            case RelicEffect.BoostMultiplier:
                ctx._boostMultiplier?.Invoke(relic._amount);
                break;
            default:
                Debug.Log($"Relic {relic._displayName}: effect {relic._effect} is not implemented yet.");
                return;
        }

        Debug.Log($"Relic triggered: {relic._displayName}");
    }

    public void ResetRelics()
    {
        _owned.Clear();
        OnChanged?.Invoke();
        _firedThisBoard.Clear(); 
        _firedThisBattle.Clear();
    }
}
public class RelicContext
{
    public IFighter _player;
    public IFighter _enemy;
    public bool _playerMovesFirst;
    public string _playerSide;
    public string _enemySide;
    public string[] _board;
    public int _lastCell = -1;
    public BoardResult _boardResult;
    public BoardResult _previousResult;
    public System.Action<float> _boostMultiplier;
}