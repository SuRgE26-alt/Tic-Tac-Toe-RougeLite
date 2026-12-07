using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    [SerializeField] private int _coins;

    public int Coins => _coins;
    public event System.Action OnChanged;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddCoins(int amount)
    {
        _coins += amount;
        OnChanged?.Invoke();
        Debug.LogWarning("Coins earned, total: " + _coins);
    }

    public bool TrySpend(int amount)
    {
        if (amount > _coins) return false;

        _coins -= amount;
        OnChanged?.Invoke();
        return true;
    }

    public void RemoveCoins(int amount)
    {
        if(0 >=  _coins) return;
        _coins -= amount;
        OnChanged?.Invoke();
        Debug.LogWarning("coins removed, total: " + _coins);
    }

    public void ResetCoins()
    {
        _coins = 0;
        OnChanged?.Invoke();
    }
}