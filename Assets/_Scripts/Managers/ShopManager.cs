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

    [Header("Tiles")]
    [SerializeField] private TileCard _tileCardPrefab;
    [SerializeField] private Transform _tileCardParent;
    [SerializeField, Min(1)] private int _tileStockSize = 3;

    [Header("Board maker")]
    [SerializeField] private GameObject _boardMakerPanel;

    private List<TilesSO> _tileStock = new List<TilesSO>();
    private readonly List<TileCard> _tileCards = new List<TileCard>();

    private List<RelicSO> _stock;
    private readonly List<RelicCardShop> _cards = new List<RelicCardShop>();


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

        TileInventory tiles = TileInventory.Instance;
        if (tiles != null)
        {
            _tileStock = tiles.RollShopStock(_tileStockSize);

            foreach (TilesSO tile in _tileStock)
            {
                TilesSO item = tile;
                TileCard card = Instantiate(_tileCardPrefab, _tileCardParent);
                card.Init(item, () => tiles.TryPurchase(item));
                _tileCards.Add(card);
            }

            tiles.OnChanged += Refresh;
        }

        if (LayoutManager.Instance != null) LayoutManager.Instance.OnChanged += Refresh;
        if (_boardMakerPanel != null) _boardMakerPanel.SetActive(false);

        relics.OnChanged += Refresh;
        coins.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (RelicManager.Instance != null) RelicManager.Instance.OnChanged -= Refresh;
        if (CoinManager.Instance != null) CoinManager.Instance.OnChanged -= Refresh;
        if (TileInventory.Instance != null) TileInventory.Instance.OnChanged -= Refresh;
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

        TileInventory inventory = TileInventory.Instance;
        if (inventory != null)
        {
            for (int i = 0; i < _tileCards.Count; i++)
                _tileCards[i].UpdateState(inventory.GetOwned(_tileStock[i]), coins >= _tileStock[i]._price);
        }

    }

    public void OpenBoardMaker()
    {
        _boardMakerPanel.SetActive(true);
    }

    public void CloseBoardMaker()
    {
        _boardMakerPanel.SetActive(false);
    }

    public void ContinueToMap()
    {
        SceneManager.LoadScene(_mapSceneName);
    }
}