using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private List<LevelData> _levels;
    [SerializeField] private BlocksGenerator _blocksGenerator;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private BallCreator _ballCreator;

    private int _currentLevel = 0;
    private int _startScore;

    public void Start()
    {
        LoadLevel();
    }
    private void OnGUI()
    {
        GUI.Label(new Rect(20, 40, 200, 40), "Уровень: " + (_currentLevel + 1));
    }

    public void NextLevel()
    {
        if (_currentLevel + 1 < _levels.Count)
        {
            _currentLevel++;

            BallMove[] balls = FindObjectsByType<BallMove>();

            foreach (BallMove ball in balls)
            {
                Destroy(ball.gameObject);
            }

            LoadLevel();
            _ballCreator.Create();
        }
    }
    public bool IsLastLevel()
    {
        return _currentLevel == _levels.Count - 1;
    }

    public bool LoadLevel()
    {
        _startScore = _scoreManager.GetScore();

        _blocksGenerator.GenerateLevel(_levels[_currentLevel]);
        return true;
    }
    public void RestartLevel()
    {
        _scoreManager.SetScore(_startScore);
        LoadLevel();
        _ballCreator.Create();
    }
}
