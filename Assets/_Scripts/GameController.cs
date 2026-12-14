using System.Collections;
using UnityEngine.Rendering;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class Player
{
    public Image _panel;
    public TextMeshProUGUI _text;
    public GameObject _multiplierImage;
    public Button _chooseSideButton;
}

[System.Serializable]
public class PlayerColor
{
    public Color _panelColor;
    public Color _textColor;
}

public enum BoardResult
{
    Unfinished,
    PlayerWon,
    EnemyWon,
    Draw
}

public enum EncounterResult { Won, Lost, Draw }

public class GameController : MonoBehaviour
{
    [Header("Victory")]
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    [Header ("Boards")]
    [SerializeField] private TicTacToeBoard[] _boards; //boards, 9 should be added
    public TextMeshProUGUI[] _buttonList;

    [Header("Reward Panel")]
    [SerializeField] private GameObject _rewardPanel;
    [SerializeField] private TextMeshProUGUI _coinChoiceText;
    [SerializeField] private TextMeshProUGUI _healChoiceText;

    [Header("Coin flip")]
    [SerializeField] private GameObject _coinFlipPanel;
    [SerializeField] private GameObject _coinXImage;
    [SerializeField] private GameObject _coinOImage;
    [SerializeField] private float _flipDuration = 1.5f;       // how long the shuffle lasts
    [SerializeField] private float _flipStartInterval = 0.07f; // starting swap speed, it slows down
    [SerializeField] private float _flipResultHold = 1f;       // how long the result stays up

    [Header("Relic drop panel")]
    [SerializeField] private GameObject _relicDropPanel;
    [SerializeField] private Image _relicDropIcon;
    [SerializeField] private TextMeshProUGUI _relicDropName;
    [SerializeField] private TextMeshProUGUI _relicDropDescription;

    private bool _playerStartsFirst;

    [Header("Enemy AI")]
    [SerializeField] private EnemyAi _enemyAi;
    [SerializeField] private float _aiThinkTime = 0.6f;
    [SerializeField] private float _abilityCastTime = 0.5f;

    [Header("Boss steal panel")]
    [SerializeField] private GameObject _stealPanel;
    [SerializeField] private Transform _stealRelicParent;
    [SerializeField] private Relic _relicPrefab;
    [SerializeField] private float _stealPanelHold = 2f;


    [Header("SeamLine and Board Transition")]
    [SerializeField] private SeamLineOverlay _seamLineOverlay;
    [SerializeField] private BoardsView _boardsView;
    [SerializeField] private float _waitAfterLastMove = 0.6f;
    [SerializeField] private float _seamRevealDelay = 0.5f;
    [SerializeField] private float _overviewHold = 2f;
    [SerializeField] private float _lineMultiplier = 2f;

    [Header("Scene Names")]
    [SerializeField] private string _shopSceneName = "Shop";
    [SerializeField] private string _mapSceneName = "Map";

    private float _playerMultiplier = 1f;
    private float _enemyMultiplier = 1f;

    private TextMeshProUGUI[] _allCells = new TextMeshProUGUI[81];
    private BoardResult[] _results = new BoardResult[9];
    private List<Block> _blocks = new List<Block>();
    private List<RelicSO> _lastStolen = new List<RelicSO>();
    private readonly List<GameObject> _stealChips = new List<GameObject>();
    private readonly List<TileType> _playerOnlyTypes = new List<TileType>();

    [Header("Public Variables")]
    public GameObject _resultPanel;
    public GameObject _deathPanel;
    public TextMeshProUGUI _resultText;
    public GameObject _startInfo;
    public EnemyHealth _enemyHealth;
    public PlayerHealth _playerHealth;

    private string _playerSide;
    private string _aiSide;
    private bool _gameOver;
    private bool _lastMoverWasPlayer;
    private bool _rewardPending;
    private bool _playerMultiplierActive;
    private bool _enemyMultiplierActive;
    private int _lastCell = -1;
    private int _moveCount;
    private int _activeIndex;

    public bool _playerMove;
    public bool IsGameOver => _gameOver;

    public Player _playerPanel;
    public Player _enemyPanel;
    public PlayerColor _activePlayerColor;
    public PlayerColor _inactivePlayerColor;
    private RelicSO _droppedRelic;

    private EncounterResult _lastResult;

    public event System.Action<int, BoardResult> OnBoardFinished;
    public event System.Action<string, int[]> OnSeamLineMade;
    public event System.Action OnEncounterOver;
    public event System.Action<EncounterResult> OnEncounterResult;
    public event System.Action<Block> OnPlayerBlocked;

    public static readonly int[][] WinPatterns =
    {
        new int[] { 0, 1, 2 }, // Top row
        new int[] { 3, 4, 5 }, // Middle row
        new int[] { 6, 7, 8 }, // Bottom row
        new int[] { 0, 3, 6 }, // Left column
        new int[] { 1, 4, 7 }, // Middle column
        new int[] { 2, 5, 8 }, // Right column
        new int[] { 0, 4, 8 }, // Diagonal from top-left to bottom-right
        new int[] { 2, 4, 6 }  // Diagonal from top-right to bottom-left
    };


    private void Awake()
    {
        _resultPanel.SetActive(false);
        _coinFlipPanel.SetActive(false);
        SetGameControllerRef();
        SetPlayerColorsInactive();
        _boardsView.SnapToOverview();
        SetupBoards();
        LockAllBoards();
        _startInfo.SetActive(true);
        _playerMove = true;
        _rewardPending = false;
        _rewardPanel.SetActive(false);
        HideStealPanel();
        _playerPanel._text.text = "";
        _enemyPanel._text.text = "";
        _droppedRelic = null;
    }

    void Start()
    {
        ApplyLayoutRotation();
        ReturnStolenFromBoss();
    }

    public void ApplyLayoutRotation()
    {
        if (LayoutManager.Instance == null) return;

        for (int i = 0; i < _boards.Length; i++)
        {
            TilesSO[] tiles = LayoutManager.Instance.GetTilesForBoard(i);
            if (tiles != null) _boards[i].ApplyLayout(tiles);
        }
    }

    private IEnumerator AiTurnCoroutine()
    {
        yield return new WaitForSeconds(_aiThinkTime);

        if (_gameOver || _playerMove) yield break;

        _enemyAi.MakeMove();
    }

    IEnumerator CastPowerCoroutine()
    {
        if(_enemyAi.TryCastpower())
        {
            yield return new WaitForSeconds(_abilityCastTime);
        }
    }

    void SetGameControllerRef()
    {
        _enemyAi.SetGameControllerRef(this);

        for (int i = 0; i < _buttonList.Length; i++)
        {
            _buttonList[i].GetComponentInParent<GridSpaceButton>().SetGameControllerRef(this);
        }
    }

    public void SetStartingSide(string startingSide)
    {
        _playerSide = startingSide;

        _aiSide = (_playerSide == "X") ? "O" : "X"; // For when I forget how this works : in bracets is the if and then if true the first one will run else the second one will

        _playerPanel._text.text = _playerSide;
        _enemyPanel._text.text = _aiSide;

        _startInfo.SetActive(false);
        StartCoroutine(CoinFlipRoutine());
    }

    bool EnemyAlwaysFirst()
    {
        return RelicManager.Instance != null && RelicManager.Instance.HasPassive(RelicPassive.EnemyAlwaysFirst);
    }

    void StartGame()
    {
        _gameOver = false;
        _activeIndex = 0;
        _playerMove = _playerStartsFirst;

        _playerHealth.ResetDefense();
        _playerHealth.ClearStrength();
        _enemyHealth.ResetDefense();
        _enemyHealth.ClearStrength();
        ResetMultipliers();
        ChoosePlayerOnlyTiles();

        if (RelicManager.Instance != null) RelicManager.Instance.ResetBattleLimits();
        StealRelicsForBoss();
        FireRelics(RelicTrigger.OnEncounterStart);
        FireBossRelics(RelicTrigger.OnEncounterStart);

        _startInfo.SetActive(false);
        StartCoroutine(BeginBoardCoroutine());
    }

    IEnumerator BeginBoardCoroutine()
    {
        yield return _boardsView.ZoomToBoard(_activeIndex);
        yield return ShowStolenCoroutine();
        yield return CastPowerCoroutine();
        if (BoardStartRelics()) yield break;

        HighlightCurrentTurn();
        _boards[_activeIndex].Unlock();

        if (!_playerMove) StartCoroutine(AiTurnCoroutine());
    }

    public string GetPlayerSide()
    {
        return _playerSide;
    }

    public string GetAISide()
    {
        return _aiSide;
    }

    public void EndTurn(int cellIndex)
    {
        _lastCell = cellIndex;

        if(CheckHealthEnd()) return;

        _lastMoverWasPlayer = _playerMove;

        if (_playerMove) _playerHealth.ClearStrength(); 
        else _enemyHealth.ClearStrength();

        if (_playerMove) TickBlocks();

        if (_playerMove)
        {
            FireRelics(RelicTrigger.OnPlayerMove);
            if (CheckHealthEnd()) return;
        }
        else
        {
            FireBossRelics(RelicTrigger.OnPlayerMove);
            if (CheckHealthEnd()) return;
        }

        TicTacToeBoard board = _boards[_activeIndex];

        bool playerWon = board.HasWon(_playerSide);
        bool aiWon = board.HasWon(_aiSide);

        if(playerWon || aiWon || board.IsFull)
        {
            FinishBoard(playerWon, aiWon);
        }
        else
        {
            ChangeSides();
        }

    }

    #region Coin Flip

    IEnumerator CoinFlipRoutine()
    {
        _coinFlipPanel.SetActive(true);

        string landed = EnemyAlwaysFirst() ? _aiSide : (Random.value < 0.5f ? "X" : "O");
        bool showX = Random.value < 0.5f;
        float elapsed = 0f;
        float interval = _flipStartInterval;

        while (elapsed < _flipDuration)
        {
            ShowCoinFace(showX);
            showX = !showX;

            yield return new WaitForSeconds(interval);
            elapsed += interval;
            interval *= 1.12f;                               // each swap is a bit slower
        }

        ShowCoinFace(landed == "X");
        yield return new WaitForSeconds(_flipResultHold);

        _coinFlipPanel.SetActive(false);
        _playerStartsFirst = (landed == _playerSide);
        StartGame();
    }

    void ShowCoinFace(bool showX)
    {
        _coinXImage.SetActive(showX);
        _coinOImage.SetActive(!showX);
    } 

    #endregion

    void FinishBoard(bool playerWon, bool aiWon)
    {
        BoardResult result = playerWon ? BoardResult.PlayerWon 
            : aiWon ? BoardResult.EnemyWon 
            : BoardResult.Draw;

        if (playerWon) GrantMultiplier(true);
        else if (aiWon) GrantMultiplier(false);

        int finishedIndex = _activeIndex;

        _results[finishedIndex] = result;
        _boards[finishedIndex].Lock();
        ClearBlocks();
        //Debug.Log($"Board {finishedIndex + 1} finished: {result}");
        OnBoardFinished?.Invoke(finishedIndex, result);
        FireRelics(RelicTrigger.OnBoardEnd);
        FireBossRelics(RelicTrigger.OnBoardEnd);
        if (CheckHealthEnd()) return;

        List<int[]> seamLines = ScoreSeamLines(finishedIndex);
        StartCoroutine(BoardTransitionCoroutine(finishedIndex, seamLines));
    }

    List<int[]> ScoreSeamLines(int finishedBoard)
    {
        List<int[]> found = new List<int[]>();
        HashSet<string> sidesWithLine = new HashSet<string>();

        foreach (int[] line in BoardLines.SeamLinesByLastBoard[finishedBoard])
        {
            string owner = _allCells[line[0]].text;
            if (owner == "" || sidesWithLine.Contains(owner)) continue;

            if (_allCells[line[1]].text == owner && _allCells[line[2]].text == owner)
            {
                found.Add(line);
                sidesWithLine.Add(owner);
            }
        }

        return found;
    }

    IEnumerator BoardTransitionCoroutine(int finishedIndex, List<int[]> seamLines)
    {
        SetPlayerColorsInactive();

        yield return new WaitForSeconds(_waitAfterLastMove);
        yield return _boardsView.ZoomToOverview();

        foreach (int[] line in seamLines)
        {
            string owner = _allCells[line[0]].text;
            yield return _seamLineOverlay.Reveal(owner, new[] { _allCells[line[0]], _allCells[line[1]], _allCells[line[2]] });
            //Debug.Log($"{owner} made a seam line: {line[0]}, {line[1]}, {line[2]}");
            OnSeamLineMade?.Invoke(owner, line);
            GrantMultiplier(owner == _playerSide);
            if (owner == _playerSide) FireRelics(RelicTrigger.OnPlayerSeamLine);
            else FireBossRelics(RelicTrigger.OnPlayerSeamLine); 
            if (CheckHealthEnd()) yield break;
            yield return new WaitForSeconds(_seamRevealDelay);
        }

        yield return new WaitForSeconds(_overviewHold);

        if(finishedIndex >= _boards.Length - 1)
        {
            EncounterOver();
            yield break;
        }

        _activeIndex = finishedIndex + 1;
        yield return _boardsView.ZoomToBoard(_activeIndex);
        yield return CastPowerCoroutine();
        StartNextBoard();
        _seamLineOverlay.Clear();
    }

    void StartNextBoard()
    {
        _playerMove = EnemyAlwaysFirst() ? false : !_lastMoverWasPlayer;
        if (BoardStartRelics()) return;
        HighlightCurrentTurn();

        if (!_playerMove)
        {
            StartCoroutine(AiTurnCoroutine());
        }

        _boards[_activeIndex].Unlock();
    }

    public string[] GetBoardState()
    {
        return _boards[_activeIndex].GetState();
    }

    public void ClaimCell(int index, string side)
    {
        _boards[_activeIndex].ClaimCell(index, side);
    }

    void SetPlayerColors(Player newPlayer, Player oldPlayer)
    {
        newPlayer._panel.color = _activePlayerColor._panelColor;
        newPlayer._text.color = _activePlayerColor._textColor;
        oldPlayer._panel.color = _inactivePlayerColor._panelColor;
        oldPlayer._text.color = _inactivePlayerColor._textColor;
    }

    #region Old Win Loose Code

    void GameOver(string winningPlayer)
    {
        _gameOver = true;
        SetBoardInteractable(false);

        if(winningPlayer == "Draw")
        {
            SetResultText("It's a Draw!");
            SetPlayerColorsInactive();
        }
        else
        {
            SetResultText(winningPlayer + " Wins!");
        }

    }

    bool HasWon(string side)
    {
        foreach (var line in WinPatterns)
        {
            if (_buttonList[line[0]].text == side && 
                _buttonList[line[1]].text == side && 
                _buttonList[line[2]].text == side)
            {
                return true;
            }
        }
        return false;
    }

    #endregion

    void ChangeSides()
    {
        _playerMove = !_playerMove;
        HighlightCurrentTurn();

        if (_playerMove)
        {
            if (!PlayerHasPlayableCell()) _blocks.RemoveAll(b => b._mode == BlockMode.Lock);
            RefreshBoard();
        }

        if (!_playerMove)
        {
            StartCoroutine(AiTurnCoroutine());
        }
    }

    void EncounterOver()
    {
        if (_gameOver) return;

        StopAllCoroutines();
        _gameOver = true;
        LockAllBoards();
        ClearBlocks();
        SetPlayerColorsInactive();

        EncounterResult result = GetEncounterResult();

        _lastResult = result;

        ReturnStolenFromBoss();

        if (result == EncounterResult.Won && _enemyAi.IsFinalBoss)
        {
            ResetRun();
            _victoryPanel.SetActive(true);

            OnEncounterResult?.Invoke(result);
            OnEncounterOver?.Invoke();
            return;
        }

        HideStealPanel();

        if (result == EncounterResult.Lost) ResetRun();

        if (result == EncounterResult.Won)
        {
            _rewardPending = true;
            _coinChoiceText.text = $"{_enemyAi.CoinReward} coins";
            _healChoiceText.text = $"{_enemyAi.HealReward} HP";
            TryDropRelic();
            _rewardPanel.SetActive(true);
        }

        string title = result == EncounterResult.Won ? "You Won!" : result == EncounterResult.Lost ? "You Lost!" : "It's a Draw!";

        int player = 0, enemy = 0, draws = 0;
        foreach(BoardResult r in _results)
        {
            if (r == BoardResult.PlayerWon) player++;
            else if (r == BoardResult.EnemyWon) enemy++;
            else if(r == BoardResult.Draw) draws++;
        }

        string summary = $"{title}\nYou: {_playerHealth.CurrentHealth} HP   Enemy: {_enemyHealth.CurrentHealth} HP";
        if (result != EncounterResult.Lost && _lastStolen.Count > 0)
            summary += "\nRelics returned: " + string.Join(", ", _lastStolen.ConvertAll(r => r._displayName));
        SetResultText(summary);
        OnEncounterResult?.Invoke(result);
        OnEncounterOver?.Invoke();
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(_mainMenuSceneName);
    }

    EncounterResult GetEncounterResult()
    {
        float player = _playerHealth.CurrentHealth;
        float enemy = _enemyHealth.CurrentHealth;

        if (enemy < player) return EncounterResult.Won;     // lower health loses
        if (player < enemy) return EncounterResult.Lost;
        return EncounterResult.Draw;                         // a tie is a draw
    }

    // Returns true if the encounter just ended (or already had).
    bool CheckHealthEnd()
    {
        if (_gameOver) return true;
        if (_playerHealth.CurrentHealth > 0 && _enemyHealth.CurrentHealth > 0) return false;

        EncounterOver();
        return true;
    }

    public void SetResultText(string value)
    {
        _resultPanel.SetActive(true);
        _resultText.text = value;
    }

    void ResetRun()
    {
        PlayerProgress.Clear();
        Map.MapManager.ClearSavedMap();

        if (CoinManager.Instance != null) CoinManager.Instance.ResetCoins();
        if (RelicManager.Instance != null) RelicManager.Instance.ResetRelics();
        if (LayoutManager.Instance != null) LayoutManager.Instance.ResetToDefault();
        if (TileInventory.Instance != null) TileInventory.Instance.ResetInventory();
    }

    public void RestartGame()
    {
        StopAllCoroutines();
        _coinFlipPanel.SetActive(false);
        _deathPanel.SetActive(false);
        HideStealPanel();
        _boardsView.SnapToOverview();
        _seamLineOverlay.Clear();
        _droppedRelic = null;
        if (_lastResult == EncounterResult.Lost) _playerHealth.ResetHealth();
        _enemyHealth.ResetHealth();
        _playerOnlyTypes.Clear();

        _gameOver = false;
        _activeIndex = 0;
        _lastMoverWasPlayer = false;

        for (int i = 0; i < _results.Length; i++)
        {
            _results[i] = BoardResult.Unfinished;
        }

        for(int i = 0; i < _boards.Length; i++)
        {
            _boards[i].Clear();
            _boards[i].Lock();
        }

        ReturnStolenFromBoss();
        _lastStolen = new List<RelicSO>();
        ClearBlocks();
        ResetMultipliers();
        ApplyLayoutRotation();

        _resultPanel.SetActive(false);
        _startInfo.SetActive(true);

        SetPlayerColorsInactive();

        _playerMove = true;
        _rewardPending = false;
        _rewardPanel.SetActive(false);
        _playerPanel._text.text = "";
        _enemyPanel._text.text = "";
    }

    public void ToMap()
    {
        SceneManager.LoadScene(_mapSceneName);
    }

    public void ChooseCoins()
    {
        if (!_rewardPending) return;
        _rewardPending = false;

        if (CoinManager.Instance != null) CoinManager.Instance.AddCoins(_enemyAi.CoinReward);
        _rewardPanel.SetActive(false);
    }

    #region Reward Choices

    public void ChooseHeal()
    {
        if (!_rewardPending) return;
        _rewardPending = false;

        _playerHealth.Heal(_enemyAi.HealReward);
        _rewardPanel.SetActive(false);
    }

    void SetupBoards()
    {
        for(int b = 0; b < _boards.Length; b++)
        {
            _boards[b].Initialize(this);

            for(int c = 0; c < _boards[b].CellCount; c++)
            {
                _allCells[BoardLines.ToGlobal(b, c)] = _boards[b].GetCellText(c);
            }
        }

        ValidateBoards();

    }

    #endregion

    void ValidateBoards()
    {
        if(_boards.Length != 9)
        {
            //Debug.LogError($"GameController needs exactly 9 board, found only {_boards.Length}");
            return;
        }

        var seen = new HashSet<TextMeshProUGUI>();
        for(int g = 0; g < _allCells.Length; g++)
        {
            if (_allCells[g] == null) Debug.LogError($"_allCells[{g}] is empty. Check that board's cell list");
            else if (!seen.Add(_allCells[g])) Debug.LogError($"_allCells[{g}] is a cell used twice");
        }
    }

    public void DetonateBomb(int cellIndex)
    {
        _boards[_activeIndex].ClearCellsAround(cellIndex);
    }

    #region Relic Related

    void TryDropRelic()
    {
        _droppedRelic = null;

        if (RelicManager.Instance == null || !_enemyAi.CanDropRelic) return;

        float chance = _enemyAi.RelicDropChance;
        if (chance <= 0f || Random.value > chance) return;

        _droppedRelic = RelicManager.Instance.GrantRandomUnownedRelic();

        Debug.Log(_droppedRelic != null
            ? $"Relic dropped: {_droppedRelic._displayName}"
            : "Relic drop rolled, but the player already owns every relic.");

        ShowRelicDrop(_droppedRelic);
    }

    void ShowRelicDrop(RelicSO relic)
    {
        if (_relicDropPanel == null || relic == null) return;

        _relicDropIcon.sprite = relic._icon;
        _relicDropIcon.enabled = relic._icon != null;
        _relicDropName.text = relic._displayName;
        _relicDropDescription.text = relic._description;
        _relicDropPanel.SetActive(true);
    }

    public void HideRelicDrop()
    {
        if (_relicDropPanel != null) _relicDropPanel.SetActive(false);
    }

    void StealRelicsForBoss()
    {
        _lastStolen = new List<RelicSO>();

        if (RelicManager.Instance == null || !_enemyAi.StealsRelics) return;

        _lastStolen = RelicManager.Instance.StealRelics(_enemyAi.StealCount);

        if (_lastStolen.Count > 0)
            Debug.Log("Boss stole: " + string.Join(", ", _lastStolen.ConvertAll(r => r._displayName)));
    }

    void ReturnStolenFromBoss()
    {
        if (RelicManager.Instance == null) return;

        List<RelicSO> returned = RelicManager.Instance.ReturnStolenRelics();
        if (returned.Count > 0)
            Debug.Log("Relics returned: " + string.Join(", ", returned.ConvertAll(r => r._displayName)));
    }

    IEnumerator ShowStolenCoroutine()
    {
        if (_stealPanel == null || _lastStolen.Count == 0) yield break;

        foreach (GameObject chip in _stealChips) Destroy(chip);
        _stealChips.Clear();

        foreach (RelicSO relic in _lastStolen)
        {
            Relic chip = Instantiate(_relicPrefab, _stealRelicParent);
            chip.Init(relic);
            _stealChips.Add(chip.gameObject);
        }

        _stealPanel.SetActive(true);
        yield return new WaitForSeconds(_stealPanelHold);
        _stealPanel.SetActive(false);
    }

    void HideStealPanel()
    {
        if (_stealPanel != null) _stealPanel.SetActive(false);
    }

    void FireRelics(RelicTrigger trigger)
    {
        if (RelicManager.Instance == null) return;
        RelicManager.Instance.Fire(trigger, BuildRelicContext());
    }

    bool BoardStartRelics()
    {
        if (RelicManager.Instance == null) return false;

        RelicManager.Instance.ResetBoardLimits();
        FireRelics(RelicTrigger.OnBoardStart);
        FireBossRelics(RelicTrigger.OnBoardStart);
        return CheckHealthEnd();
    }

    RelicContext BuildRelicContext(bool forBoss = false)
    {
        BoardResult current = _results[_activeIndex];
        BoardResult previous = _activeIndex > 0 ? _results[_activeIndex - 1] : BoardResult.Unfinished;

        return new RelicContext
        {
            _player = forBoss ? (IFighter)_enemyHealth : (IFighter)_playerHealth,
            _enemy = forBoss ? (IFighter)_playerHealth : (IFighter)_enemyHealth,
            _playerMovesFirst = forBoss ? !_playerMove : _playerMove,
            _playerSide = forBoss ? _aiSide : _playerSide,
            _enemySide = forBoss ? _playerSide : _aiSide,
            _board = GetBoardState(),
            _boardResult = forBoss ? Mirror(current) : current,
            _previousResult = forBoss ? Mirror(previous) : previous,
            _lastCell = _lastCell,
            _boostMultiplier = forBoss ? (System.Action<float>)BoostEnemyMultiplier : (System.Action<float>)BoostPlayerMultiplier
        };
    }

    //helpers
    BoardResult Mirror(BoardResult result)
    {
        if (result == BoardResult.PlayerWon) return BoardResult.EnemyWon;
        if (result == BoardResult.EnemyWon) return BoardResult.PlayerWon;
        return result;
    }

    void BoostEnemyMultiplier(float amount)
    {
        if (!_enemyMultiplierActive) return;

        _enemyMultiplier += amount;
        UpdateMultiplierUI();
    }

    void FireBossRelics(RelicTrigger trigger)
    {
        if (RelicManager.Instance == null || RelicManager.Instance.Stolen.Count == 0) return;
        RelicManager.Instance.Fire(trigger, BuildRelicContext(true), true);
    }

    #endregion

    #region Block Effects (Elite Enemies)

    void TickBlocks()
    {
        if (_blocks.Count == 0) return;

        //Debug.Log($"Tick: {_blocks.Count} blocks before");

        foreach (Block b in _blocks) b._movesLeft--;
        _blocks.RemoveAll(b => b._movesLeft <= 0);
        RefreshBoard();

        //Debug.Log($"Tick: {_blocks.Count} blocks before");
    }

    bool BlockCovers(Block block, int cell)                  // only empty cells are ever covered
    {
        TicTacToeBoard board = _boards[_activeIndex];
        if (board.GetCellText(cell).text != "") return false;
        if (block._target == BlockTarget.RandomCells) return block._cells.Contains(cell);
        return board.GetTileType(cell) == block._tileType;
    }

    public bool IsLocked(int cell) { return IsCoveredBy(BlockMode.Lock, cell); }
    public bool IsNullified(int cell) { return IsCoveredBy(BlockMode.Nullify, cell); }
    void RefreshBoard() { _boards[_activeIndex].Refresh(); }
    void ClearBlocks() { _blocks.Clear(); foreach (TicTacToeBoard board in _boards) board.Refresh(); }

    bool IsCoveredBy(BlockMode mode, int cell)
    {
        foreach (Block b in _blocks)
            if (b._mode == mode && BlockCovers(b, cell)) return true;
        return false;
    }

    bool PlayerHasPlayableCell()
    {
        TicTacToeBoard board = _boards[_activeIndex];
        for (int i = 0; i < board.CellCount; i++)
            if (board.GetCellText(i).text == "" && !IsLocked(i)) return true;
        return false;
    }

    public bool TryGetBlockAt(int cell, out BlockMode mode, out int movesLeft)
    {
        mode = BlockMode.Lock;
        movesLeft = 0;
        bool found = false;

        foreach (Block b in _blocks)
        {
            if (!BlockCovers(b, cell)) continue;

            // if two blocks cover one cell, Lock wins over Nullify
            if (!found || (b._mode == BlockMode.Lock && mode != BlockMode.Lock))
            {
                mode = b._mode;
                movesLeft = b._movesLeft;
                found = true;
            }
        }
        return found;
    }

    public bool AddBlock(BlockTarget target, BlockMode mode, int cellCount, TileType tileType, int duration)
    {
        TicTacToeBoard board = _boards[_activeIndex];
        Block block = new Block
        {
            _target = target,
            _mode = mode,
            _tileType = tileType,
            _movesLeft = duration,
            _cells = new List<int>()
        };

        if (target == BlockTarget.RandomCells)
        {
            List<int> empty = board.GetEmptyCells();
            for (int i = 0; i < cellCount && empty.Count > 0; i++)
            {
                int pick = Random.Range(0, empty.Count);
                block._cells.Add(empty[pick]);
                empty.RemoveAt(pick);
            }
        }

        bool coversSomething = false;
        for (int i = 0; i < board.CellCount; i++)
            if (BlockCovers(block, i)) coversSomething = true;
        if (!coversSomething) return false;                 // nothing to block, skip the cast

        //Debug.Log($"AddBlock {target}/{mode}, {duration} moves. Blocks before: {_blocks.Count}");

        _blocks.Add(block);
        if (mode == BlockMode.Lock && !PlayerHasPlayableCell())   // safety rule
        {
            _blocks.Remove(block);
            return false;
        }

        RefreshBoard();
        OnPlayerBlocked?.Invoke(block);
        return true;
    }

    public bool AddBlock(EnemyPowerSO power)
    {
        return AddBlock(power._target, power._mode, power._cellCount, power._tileType, power._duration);
    }

    #endregion

    #region Multiplier Effects

    void GrantMultiplier(bool toPlayer)
    {
        if (toPlayer)
        {
            _playerMultiplier = _lineMultiplier;
            _playerMultiplierActive = true;
        }
        else
        {
            _enemyMultiplier = _lineMultiplier;
            _enemyMultiplierActive = true;
        }

        UpdateMultiplierUI();
    }

    public float ConsumeMultiplier(string side)
    {
        bool isPlayer = (side == _playerSide);
        bool active = isPlayer ? _playerMultiplierActive : _enemyMultiplierActive;
        float value = active ? (isPlayer ? _playerMultiplier : _enemyMultiplier) : 1f;

        if (isPlayer) _playerMultiplierActive = false;
        else _enemyMultiplierActive = false;

        UpdateMultiplierUI();
        return value;
    }

    void BoostPlayerMultiplier(float amount)
    {
        if (!_playerMultiplierActive) return;

        _playerMultiplier += amount;
        UpdateMultiplierUI();
    }

    void ResetMultipliers()
    {
        _playerMultiplierActive = false;
        _enemyMultiplierActive = false;
        UpdateMultiplierUI();
    }

    void UpdateMultiplierUI()
    {
        ShowMultiplier(_playerPanel, _playerMultiplierActive, _playerMultiplier);
        ShowMultiplier(_enemyPanel, _enemyMultiplierActive, _enemyMultiplier);
    }

    void ShowMultiplier(Player panel, bool active, float value)
    {
        if (panel._multiplierImage != null) panel._multiplierImage.SetActive(active);
    }

    void ChoosePlayerOnlyTiles()
    {
        _playerOnlyTypes.Clear();

        if (RelicManager.Instance == null || !RelicManager.Instance.HasPassive(RelicPassive.PlayerOnlyTile)) return;

        List<TileType> pool = new List<TileType> { TileType.Attack, TileType.Shield, TileType.Heal };
        int count = Random.value < 0.5f ? 1 : 2;

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, pool.Count);
            _playerOnlyTypes.Add(pool[index]);
            pool.RemoveAt(index);
        }

        Debug.Log("That's Mine: player-only tiles are " + string.Join(", ", _playerOnlyTypes));
    }

    public bool IsPlayerOnlyTile(TileType type)
    {
        return _playerOnlyTypes.Contains(type);
    }


    #endregion

    public void OpenShop()
    {
        SceneManager.LoadScene(_shopSceneName);
    }

    void HighlightCurrentTurn()
    {
        if (_playerMove) SetPlayerColors(_playerPanel, _enemyPanel);
        else SetPlayerColors(_enemyPanel, _playerPanel);
    }

    void SetBoardInteractable(bool toggle)
    {
        for (int i = 0; i < _buttonList.Length; i++)
        {
            _buttonList[i].GetComponentInParent<Button>().interactable = toggle;
        }
    }

    void LockAllBoards()
    {
        for(int i = 0; i < _boards.Length; i++)
        {
            _boards[i].Lock();
        }
    }

    void SetPlayerColorsInactive()
    {
        _playerPanel._panel.color = _inactivePlayerColor._panelColor;
        _playerPanel._text.color = _inactivePlayerColor._textColor;
        _enemyPanel._panel.color = _inactivePlayerColor._panelColor;
        _enemyPanel._text.color = _inactivePlayerColor._textColor;
    }
}
