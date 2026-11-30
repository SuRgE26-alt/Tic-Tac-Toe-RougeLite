using UnityEngine;

public class RelicsDisplayer : MonoBehaviour
{
    [SerializeField] private Transform _relicDisplayer;
    [SerializeField] private Relic _relicPrefab;

    void Start()
    {
        RelicManager relics = RelicManager.Instance;

        foreach(RelicSO relic in relics.Owned)
        {
            RelicSO item = relic;
            Relic card = Instantiate(_relicPrefab, _relicDisplayer);
            card.Init(item);
        }
    }
}
