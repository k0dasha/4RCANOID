using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int _score = 0;

    public void AddScore(int score)
    {
        _score += score;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(30, 40, 200, 40), "Счёт: " + _score);
    }
    public int GetScore()
{
    return _score;
}

    public void SetScore(int score)
    {
        _score = score;
    }
}
