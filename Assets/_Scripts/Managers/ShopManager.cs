using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    [Header("Relics")]
    [SerializeField] private RelicCardShop _cardPrefab;
    [SerializeField] private Transform _cardParent;
    [SerializeField] private TextMeshProUGUI _coinsText;
    [SerializeField] private string _mapSceneName = "Map";
    [SerializeField, Min(1)] private int _stockSize = 2;
    [SerializeField] private GameObject _soldOutText;

    [Header("Layouts")]
    [SerializeField] private LayoutCardShop _layoutCardPrefab;
    [SerializeField] private Transform _layoutCardParent;
    [SerializeField, Min(0)] private int _layoutStockSize = 1;
    [SerializeField] private GameObject _layoutSoldOutText;

    private List<RelicSO> _stock;
    private readonly List<RelicCardShop> _cards = new List<RelicCardShop>();

    private List<BoardLayoutSO> _layoutStock = new List<BoardLayoutSO>();
    private readonly List<LayoutCardShop> _layoutCards = new List<LayoutCardShop>();

    void Start()
    {
        //relics stuff
        RelicManager relics = RelicManager.Instance;
        CoinManager coins = CoinManager.Instance;
        if (relics == null || coins == null)
        {
            Debug.LogError("ShopManager: RelicManager or CoinManager is missing.");
            return;
        }

        _stock = relics.RollShopStock(_stockSize);

        foreach (RelicSO relic in _stock)
        {
            RelicSO item = relic;
            RelicCardShop card = Instantiate(_cardPrefab, _cardParent);
            card.Init(item, () => relics.TryPurchase(item));
            _cards.Add(card);
        }

        if (_soldOutText != null) _soldOutText.SetActive(_stock.Count == 0); 

        //layout stuff
        LayoutManager layouts = LayoutManager.Instance;
        if (layouts != null)
        {
            _layoutStock = layouts.RollShopStock(_layoutStockSize);

            foreach (BoardLayoutSO layout in _layoutStock)
            {
                BoardLayoutSO item = layout;
                LayoutCardShop card = Instantiate(_layoutCardPrefab, _layoutCardParent);
                card.Init(item, () => layouts.TryPurchase(item));
                _layoutCards.Add(card);
            }

            layouts.OnChanged += Refresh;
        }

        if (_layoutSoldOutText != null) _layoutSoldOutText.SetActive(_layoutStock.Count == 0); 

        relics.OnChanged += Refresh;
        coins.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (RelicManager.Instance != null) RelicManager.Instance.OnChanged -= Refresh;
        if (CoinManager.Instance != null) CoinManager.Instance.OnChanged -= Refresh;
        if (LayoutManager.Instance != null) LayoutManager.Instance.OnChanged -= Refresh;
    }

    void Refresh()
    {
        // relic
        RelicManager relics = RelicManager.Instance;
        int coins = CoinManager.Instance.Coins;

        _coinsText.text = coins.ToString();

        for (int i = 0; i < _cards.Count; i++)
        {
            RelicSO relic = _stock[i];
            _cards[i].UpdateState(relics.Owns(relic), coins >= relic._price, relic);
        }

        //layout
        LayoutManager layoutManager = LayoutManager.Instance;
        if (layoutManager != null)
        {
            for (int i = 0; i < _layoutCards.Count; i++)
            {
                BoardLayoutSO layout = _layoutStock[i];
                _layoutCards[i].UpdateState(layoutManager.Owns(layout), coins >= layout._price, layout);
            }
        }
    }

    public void ContinueToMap()
    {
        SceneManager.LoadScene(_mapSceneName);
    }
}