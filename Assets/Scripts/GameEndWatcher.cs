using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndWatcher : MonoBehaviour
{
    [SerializeField] private float _loseDelay = 1.0f;
    [SerializeField] private float _winDelay = 0.5f;

    private bool _gameEnded;
    private bool _win;
    private float _loseTimer = -1f;
    private float _winTimer = -1f;

    private void Update()
    {
        if (_gameEnded) return;

        Block[] blocks = FindObjectsByType<Block>(FindObjectsSortMode.None);
        if (blocks.Length == 0)
        {
            if (_winTimer < 0f) _winTimer = _winDelay;
            _winTimer -= Time.deltaTime;
            if (_winTimer <= 0f)
            {
                EndGame(true);
                return;
            }
        }
        else
        {
            _winTimer = -1f;
        }

        BallMove[] balls = FindObjectsByType<BallMove>(FindObjectsSortMode.None);
        if (balls.Length == 0)
        {
            if (_loseTimer < 0f) _loseTimer = _loseDelay;
            _loseTimer -= Time.deltaTime;
            if (_loseTimer <= 0f)
            {
                EndGame(false);
                return;
            }
        }
        else
        {
            _loseTimer = -1f;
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
        if (!_gameEnded) return;

        // Затемнение
        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = 360f;
        float h = 180f;
        float x = (Screen.width - w) / 2f;
        float y = (Screen.height - h) / 2f;

        GUI.Box(new Rect(x, y, w, h), "");

        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 28,
            fontStyle = FontStyle.Bold
        };
        title.normal.textColor = _win ? Color.green : Color.red;
        GUI.Label(new Rect(x, y + 20f, w, 40f), _win ? "ПОБЕДА!" : "ПРОИГРЫШ", title);

        if (GUI.Button(new Rect(x + 60f, y + 90f, w - 120f, 40f), "Начать заново"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
