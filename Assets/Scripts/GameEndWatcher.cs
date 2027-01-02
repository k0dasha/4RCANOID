using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndWatcher : MonoBehaviour
{
    private bool _gameEnded;
    private bool _allLevelsCompleted;
    private bool _win;

    [SerializeField] private LevelManager levelManager;

    private void Update()
    {
        if (_gameEnded)
            return;

        Block[] blocks = FindObjectsByType<Block>();
        BallMove[] balls = FindObjectsByType<BallMove>();

        if (blocks.Length == 0)
        {
            EndGame(true);
        }

        if (balls.Length == 0)
        {
            EndGame(false);
        }
    }

    private void EndGame(bool win)
    {
        _gameEnded = true;
        _win = win;
        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        if (!_gameEnded)
            return;

        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(
            new Rect(0, 0, Screen.width, Screen.height),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;

        float width = 360f;
        float height = 180f;
        float x = (Screen.width - width) / 2f;
        float y = (Screen.height - height) / 2f;

        GUI.Box(new Rect(x, y, width, height), "");

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontSize = 28;
        title.fontStyle = FontStyle.Bold;
        title.normal.textColor = _win ? Color.green : Color.red;

        GUI.Label(
            new Rect(x, y + 20f, width, 40f),
            _allLevelsCompleted ? "КОНЕЦ!" : (_win ? "ПОБЕДА!" : "ПРОИГРЫШ"),
            title
        );

        if (!_win) {
            if (GUI.Button(
                new Rect(x + 60f, y + 90f, width - 120f, 40f),
                "Начать заново"))
            {
                Time.timeScale = 1f;

                levelManager.RestartLevel();

                _gameEnded = false;
            }
        }

        if (_win)
        {
            if (levelManager.IsLastLevel())
            {
                _allLevelsCompleted = true;
                if (GUI.Button(
                    new Rect(x + 60f, y + 90f, width - 120f, 40f),
                    "Начать сессию заново"))
                {
                    Time.timeScale = 1f;
                        SceneManager.LoadScene(
                        SceneManager.GetActiveScene().buildIndex
                    );
                }
            }
            else
            {
                if (GUI.Button(
                    new Rect(x + 60f, y + 90f, width - 120f, 40f),
                    "Дальше"))
                {
                    Time.timeScale = 1f;
                    levelManager.NextLevel();
                    _gameEnded = false;
                }
            }
        }
    }
}
