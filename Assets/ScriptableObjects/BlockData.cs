using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BlockData", menuName = "GameData/Create/BlockData")]
public class BlockData : ScriptableObject
{
    public GameObject prefab;
    public List<Sprite> sprites;
    public int Score;
}
