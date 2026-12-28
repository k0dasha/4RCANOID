using UnityEngine;
using System.Collections.Generic;

public class Block : MonoBehaviour
{
    private ScoreManager _scoreManager;
    private static int _count = 0;
    private List<Sprite> _sprites;
    private int _score;
    private SpriteRenderer _spriteRenderer;
    private int _life;
    public void SetData(BlockData blockData)
    {
        _sprites = new List<Sprite>(blockData.sprites);
        _score = blockData.Score;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _scoreManager = FindAnyObjectByType<ScoreManager>();
        _life = _sprites.Count;
        _spriteRenderer.sprite = _sprites[_life - 1];
    }
    public void ApplyDamage()
    {
        _life--;
        if (_life < 1)
        {
            _scoreManager.AddScore(_score);
            Destroy(gameObject);
            
        }
        else{
            _spriteRenderer.sprite = _sprites[_life - 1];
        }
    }
    private void OnEnable()
    {
        _count++;
    }
    private void OnDisable()
    {
        _count--;
        if (_count < 1)
        {
            Debug.Log("Блок уничтожен");
        }
    }
}
