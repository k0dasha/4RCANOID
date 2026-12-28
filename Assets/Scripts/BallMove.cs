using UnityEngine;

public class BallMove : MonoBehaviour
{
    private Rigidbody2D _rigitbody2D;
    private bool _isActive;
    private Transform _transform;
    private const float _force = 500f;
    private const float offsetX = 200f;
    private float _lastPositionX;

    private void Start()
    {
        _transform = transform;
        _rigitbody2D = GetComponent<Rigidbody2D>(); 
        _rigitbody2D.bodyType = RigidbodyType2D.Kinematic;

    }
    private void Update()
    {
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.Backspace) && !_isActive)
        {
            BallActivate();
        }
#endif
#if UNITY_ANDROID
        if(Input.touchCount > 0 && !_isActive)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.tapCount > 1)
            {
                BallActivate();
            }
        }
#endif   
    }
    private void BallActivate()
    {
        _lastPositionX = transform.position.x;
        _isActive = true;
        _transform.SetParent(null);
        _rigitbody2D.bodyType = RigidbodyType2D.Dynamic;
        _rigitbody2D.AddForce(new Vector2(offsetX, _force));
    }
    public void MoveCollision(Collision2D collision)
    {
        float ballPositionX = transform.position.x;
        if (collision.gameObject.TryGetComponent(out PlayerMove player))
        {
            if(ballPositionX < _lastPositionX + 0.1 && ballPositionX > _lastPositionX - 0.1)
            {
                float collisionPointX = collision.contacts[0].point.x;
                _rigitbody2D.linearVelocity = Vector2.zero;

            }
        }
        _lastPositionX = ballPositionX;
    }
}
