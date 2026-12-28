using UnityEngine;
using System.Collections.Generic;

public class BlocksGenerator : MonoBehaviour
{
    [SerializeField] private List<BlockData> _blocks;

    private void Start()
    {
        for (int i = 0; i < _blocks.Count; i++)
        {
            GameObject game = Instantiate(_blocks[i].prefab, new Vector3(0+i,0,0), Quaternion.identity);
            if(game.TryGetComponent(out Block block))
            {
                block.SetData(_blocks[i]);
            }
        }
    }
}
