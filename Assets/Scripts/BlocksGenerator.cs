using UnityEngine;
using System.Collections.Generic;

public class BlocksGenerator : MonoBehaviour
{
    public void GenerateLevel(LevelData _levelData)
    {
        Block[] oldBlocks = FindObjectsByType<Block>();

        foreach (Block block in oldBlocks)
        {
            Destroy(block.gameObject);
        }

        for (int i = 0; i < _levelData.blocks.Count; i++)
        {
            int row = i / 6;
            int column = i % 6;

            int blocksInRow = Mathf.Min(6, _levelData.blocks.Count - row * 6);

            float x = column - (blocksInRow - 1) / 2f;
            float y = row * 5.2f;

            GameObject game = Instantiate(
                _levelData.blocks[i].prefab,
                new Vector3(x, y, 0),
                Quaternion.identity
            );

            if(game.TryGetComponent(out Block block))
            {
                block.SetData(_levelData.blocks[i]);
            }
        }
    }
}
