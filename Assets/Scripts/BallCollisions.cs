using UnityEngine;

public class BallCollisions : MonoBehaviour
{
     [SerializeField] private BallMove _ball;

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.TryGetComponent(out Block block))
        {
            block.ApplyDamage();
        }
        _ball.MoveCollision(collision);
    }
}
