using System.Collections.Generic;
using UnityEngine;

public class RelicsDisplayer : MonoBehaviour
{
    [SerializeField] private Transform _relicDisplayer;
    [SerializeField] private Relic _relicPrefab;

    [SerializeField] private bool _showStolen;      // on: shows the relics the boss holds, instead of the player's

    private readonly List<GameObject> _cards = new List<GameObject>();

    void Start()
    {
        RelicManager relics = RelicManager.Instance;

        if (relics == null) return;

        relics.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (RelicManager.Instance != null) RelicManager.Instance.OnChanged -= Refresh;
    }

    void Refresh()
    {
        foreach (GameObject card in _cards) Destroy(card);
        _cards.Clear();

        RelicManager relics = RelicManager.Instance;
        IReadOnlyList<RelicSO> source = _showStolen ? relics.Stolen : relics.Owned;

        foreach (RelicSO relic in source)
        {
            Relic card = Instantiate(_relicPrefab, _relicDisplayer);
            card.Init(relic);
            _cards.Add(card.gameObject);
        }
    }
}
