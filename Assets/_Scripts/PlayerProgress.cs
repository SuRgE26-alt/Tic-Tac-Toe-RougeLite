using UnityEngine;

public static class PlayerProgress
{
    public static bool HasHealth { get; private set; }
    public static float Health { get; private set; }
    public static int MaxHealth { get; private set; }

    public static void SetMaxHealth(int max)
    {
        MaxHealth = max;
    }

    public static void SaveHealth(float value)
    {
        Health = value;
        HasHealth = true;
    }

    public static bool IsFullHealth
    {
        get { return MaxHealth <= 0 || (HasHealth ? Health : MaxHealth) >= MaxHealth; }
    }

    public static float Heal(float amount)
    {
        if (MaxHealth <= 0) return 0;

        float current = HasHealth ? Health : MaxHealth;
        float healed = Mathf.Min(amount, MaxHealth - current);
        if (healed <= 0) return 0;

        SaveHealth(current + healed);
        return healed;
    }

    public static void Clear()
    {
        HasHealth = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        HasHealth = false;
    }
}