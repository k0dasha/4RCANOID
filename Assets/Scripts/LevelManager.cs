using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private List<LevelData> _levels;
    [SerializeField] private BlocksGenerator _blocksGenerator;

    private int _currentLevel = 0;

    public void Start()
    {
        LoadLevel();
    }

    public bool NextLevel()
{
    _currentLevel++;

    if (_currentLevel < _levels.Count)
    {
        LoadLevel();
        return true;
    }

    return false;
}

    public bool LoadLevel()
    {
        _blocksGenerator.GenerateLevel(_levels[_currentLevel]);
        return true;
    }
}
