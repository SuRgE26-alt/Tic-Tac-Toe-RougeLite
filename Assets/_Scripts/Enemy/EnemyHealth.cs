using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour, IFighter
{
    [SerializeField] private float _maxEnemyHealth;
    [SerializeField] private float _defence;
    [SerializeField] private float _strength;
    [SerializeField] private Image _enemyHealthbarImage;
    [SerializeField] private Image _enemyDefencebarImage;
    [SerializeField] private AudioClip[] _enemyHitClips;
    [SerializeField] private AudioClip _enemyHitWithShieldSound;
    private float _currentEnemyHealth;
    public float Defence => _defence;
    public float CurrentHealth => _currentEnemyHealth;
    public float Strength => _strength;

    void Start()
    {
        _currentEnemyHealth = _maxEnemyHealth;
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
        _currentEnemyHealth = _maxEnemyHealth;
    }

    public void TakeDamage(float damage)
    {
        float absorbed = Mathf.Min(_defence, damage);
        _defence -= absorbed;
        damage -= absorbed;

        if (damage <= 0) return;

        SoundFXManager._instance.PlayRandomSoundFXClip(_enemyHitClips, transform, 1f);
        _currentEnemyHealth -= damage;

        if (_currentEnemyHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (amount <= 0) return;
        _currentEnemyHealth = Mathf.Min(_currentEnemyHealth + amount, _maxEnemyHealth);
        //Debug.Log($"Healed {amount}, now {_currentEnemyHealth}/{_maxEnemyHealth}");
    }

    void DefenceBarUpdate()
    {
        float target = (float)_defence / _maxEnemyHealth;
        _enemyDefencebarImage.fillAmount = Mathf.Lerp(_enemyDefencebarImage.fillAmount, target, 5f * Time.deltaTime);
    }

    void HealthBarUpdate()
    {
        float target = (float)_currentEnemyHealth / _maxEnemyHealth;
        _enemyHealthbarImage.fillAmount = Mathf.Lerp(_enemyHealthbarImage.fillAmount, target, 5f * Time.deltaTime);
    }

    void Die()
    {
        //Debug.Log("Enemy has died.");
        //SceneManager.LoadScene("Map");
    }
}
