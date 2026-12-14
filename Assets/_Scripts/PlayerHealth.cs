using Map;
using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IFighter
{
    [SerializeField] private float _maxPlayerHealth = 100f;
    [SerializeField] private float _defence;
    [SerializeField] private Image _playerHealthbarImage;
    [SerializeField] private Image _defencebarImage;
    [SerializeField] private float _strength;

    private float _currentPlayerHealth;
    public float Defence => _defence;
    public float Strength => _strength;
    public float CurrentHealth => _currentPlayerHealth;

    GameController _gameController;

    void Start()
    {
        _currentPlayerHealth = PlayerProgress.HasHealth ? PlayerProgress.Health : _maxPlayerHealth;
        PlayerProgress.SetMaxHealth((int)_maxPlayerHealth);
    }

    void Update()
    {
        HealthBarUpdate();
        DefenceBarUpdate();
    }

    public void AddDefense(float amount)
    {
        if (amount <= 0) return;
        _defence += amount;
        //Debug.Log($"Defense +{amount}, now {_defence}");
    }
    public void ResetDefense()
    {
        _defence = 0;
    }

    public void AddStrength(float amount)
    {
        if (amount > 0f) _strength += amount;
    }

    public void ClearStrength()
    {
        _strength = 0f;
    }

    public void ResetHealth()
    {
        _currentPlayerHealth = _maxPlayerHealth;
        PlayerProgress.SaveHealth(_currentPlayerHealth);
    }

    public void TakeDamage(float damage)
    {
        float absorbed = Mathf.Min(_defence, damage);
        _defence -= absorbed;
        damage -= absorbed;

        if (damage <= 0) return;

        _currentPlayerHealth -= damage;

        PlayerProgress.SaveHealth(_currentPlayerHealth);

        if (_currentPlayerHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (amount <= 0) return;
        _currentPlayerHealth = Mathf.Min(_currentPlayerHealth + amount, _maxPlayerHealth);
        PlayerProgress.SaveHealth(_currentPlayerHealth);
        //Debug.Log($"Healed {amount}, now {_currentPlayerHealth}/{_maxPlayerHealth}");
    }

    private void Die()
    {
        //Debug.Log("Player has died.");
    }

    void DefenceBarUpdate()
    {
        float target = (float)_defence / _maxPlayerHealth;
        _defencebarImage.fillAmount = Mathf.Lerp(_defencebarImage.fillAmount, target, 5f * Time.deltaTime);
    }

    void HealthBarUpdate()
    {
        float target = (float)_currentPlayerHealth / _maxPlayerHealth;
        _playerHealthbarImage.fillAmount = Mathf.Lerp(_playerHealthbarImage.fillAmount, target, 5f * Time.deltaTime);
    }

    public void SetGameControllerRef(GameController controller)
    {
        _gameController = controller;
    }
}
