using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    public List<LevelData> levels;
    public int currentLevel;

    void Awake() => instance = this;

    public LevelData CurrentLevel() => levels[currentLevel];

    public void NextLevel()
    {
        if (currentLevel < levels.Count - 1)
            currentLevel++;
    }
}
