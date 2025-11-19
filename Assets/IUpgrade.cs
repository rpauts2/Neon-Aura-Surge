using UnityEngine;

public interface IUpgrade
{
    int CurrentLevel { get; }
    int MaxLevel { get; }
    string UpgradeName { get; }
    string GetDescription(int level);
    void LevelUp();
}