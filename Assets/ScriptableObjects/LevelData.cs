using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "LevelData", menuName = "GameData/Create/LevelData")]
public class LevelData : ScriptableObject
{
    [SerializeField] public List<BlockData> blocks;
}
