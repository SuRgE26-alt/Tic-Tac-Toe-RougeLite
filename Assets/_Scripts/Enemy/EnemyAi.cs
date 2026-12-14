using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;

public class EnemyAi : MonoBehaviour
{
    private GameController _gameController;
    [SerializeField] private EnemyDataSO _enemyData;

    public int CoinReward => _enemyData != null ? _enemyData._coinReward : 0;
    public int HealReward => _enemyData != null ? _enemyData._healReward : 0;
    public bool CanDropRelic => _enemyData != null && _enemyData._canDropRelic;
    public float RelicDropChance => _enemyData != null ? _enemyData._relicDropChance : 0f;
    public bool StealsRelics => _enemyData != null && _enemyData._stealsRelics;
    public int StealCount => _enemyData != null ? _enemyData._stealCount : 0;
    public bool IsFinalBoss => _enemyData != null && _enemyData._isFinalBoss;

    public void MakeMove()
    {
        if (_gameController.IsGameOver) return;

        string[] board = _gameController.GetBoardState();
        string aiSide = _gameController.GetAISide();
        string playerSide = _gameController.GetPlayerSide();

        List<int> freeCells = GetFreeCells(board);
        if(freeCells.Count == 0) return;

        int chosenCell;

        if(Random.value < _enemyData._mistakeChance)
        {
            chosenCell = freeCells[Random.Range(0, freeCells.Count)];
            //Debug.Log("AI made a stupid move..Lucky you!");
        }
        else
        {
            chosenCell = PickBestCell(board, freeCells, aiSide, playerSide);
            //Debug.Log("AI made a smart move!");
        }

        _gameController.ClaimCell(chosenCell, aiSide);
    }

    private int PickBestCell(string[] board, List<int> freeCells, string aiSide, string playerSide)
    {
        int bestScore = int.MinValue;
        List<int> bestCells = new List<int>();

        foreach(int cell in freeCells)
        {
            board[cell] = aiSide;
            int score = Minimax(board, playerSide, _enemyData._lookaheadDepth - 1, aiSide, playerSide);
            board[cell] = "";

            if(score > bestScore)
            {
                bestScore = score;
                bestCells.Clear();
                bestCells.Add(cell);
            }
            else if(score == bestScore)
            {
                bestCells.Add(cell);
            }
        }

        return bestCells[Random.Range(0, bestCells.Count)];
    }

    private int Minimax(string[] board, string sideToMove, int depthLeft, string aiSide, string playerSide)
    {
        if (HasWon(board, aiSide)) return 10 + depthLeft;
        if(HasWon(board, playerSide)) return -10 - depthLeft;

        List<int> freeCells = GetFreeCells(board);
        if (freeCells.Count == 0) return 0;
        if (depthLeft <= 0) return 0;

        if(sideToMove == aiSide)
        {
            int best = int.MinValue;
            foreach(int cell in freeCells)
            {
                board[cell] = aiSide;
                best = Mathf.Max(best, Minimax(board, playerSide, depthLeft - 1, aiSide, playerSide));
                board[cell] = "";
            }
            return best;
        }
        else
        {
            int best = int.MaxValue;
            foreach(int cell in freeCells)
            {
                board[cell] = playerSide;
                best = Mathf.Min(best, Minimax(board, aiSide, depthLeft - 1, aiSide, playerSide));
                board[cell] = "";
            }
            return best;
        }
    }

    private static List<int> GetFreeCells(string[] board)
    {
        List<int> free = new List<int>();
        for(int i = 0; i < board.Length; i++)
        {
            if (board[i] == "") free.Add(i);
        }
        return free;
    }

    public bool TryCastpower()
    {
        if (_enemyData == null || !_enemyData._hasPowers) return false;
        if (_enemyData._powerUps == null || _enemyData._powerUps.Length == 0) return false;

        EnemyPowerSO power = _enemyData._powerUps[Random.Range(0, _enemyData._powerUps.Length)];
        bool added = _gameController.AddBlock(power);

        Debug.Log($"Enemy cast {power.name}: {(added ? "added" : "refused (nothing to cover, Or it would leave no playable cell)")}");
        return added;
    }

    static bool HasWon(string[] board, string side)
    {
        foreach (int[] line in GameController.WinPatterns)
        {
            if (board[line[0]] == side && board[line[1]] == side && board[line[2]] == side)
                return true;
        }
        return false;
    }

    // Method to set the reference to the GameController
    public void SetGameControllerRef(GameController controller)
    {
        _gameController = controller;
    }
}

