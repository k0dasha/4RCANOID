using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D _rigitbody2D;
    private SpriteRenderer _spriteRenderer;
    private float _moveX = 0f;
    private float _speed = 15;
    private const float borderPosition = 5f;
    private void Awake()
    {
        _rigitbody2D = GetComponent<Rigidbody2D>(); 
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        float half = _spriteRenderer.size.x / 2;
        float positionX = _rigitbody2D.position.x + _moveX * _speed * Time.fixedDeltaTime;
        positionX = Mathf.Clamp(positionX, -borderPosition + half, borderPosition - half);
        _rigitbody2D.MovePosition(new Vector2(positionX, _rigitbody2D.position.y));
    }
    private void OnEnable()
    {
        PlayerInput.OnMove += Move;
    }
    private void OnDisable()
    {
        PlayerInput.OnMove -= Move;
    }

    private void Move(float moveX)
    {
        _moveX = moveX;
    }
}
