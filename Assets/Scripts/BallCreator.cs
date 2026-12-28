using System.ComponentModel;
using UnityEngine;

public class BallCreator : MonoBehaviour
{
    [SerializeField] private GameObject ballPrefab;
    private const float OffsetY = 0.5f;

    private void Start()
    {
        Create();
    }
    public void Create()
    {
        Instantiate(ballPrefab, new Vector3(transform.position.x, transform.position.y + OffsetY), Quaternion.identity, transform);
    }

}
