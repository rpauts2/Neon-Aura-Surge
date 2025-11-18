using UnityEngine;

[System.Serializable]
public class UpgradeOption
{
    public string name;
    public string description;
    public Sprite icon;
    public UpgradeType type;
    public float value;
    
    public override int GetHashCode()
    {
        return name.GetHashCode();
    }
}

public enum UpgradeType
{
    Health,
    Damage,
    Speed,
    AttackSpeed,
    CriticalChance,
    HealthRegen,
    PickupRadius,
    ExperienceGain
}