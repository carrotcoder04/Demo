using System;
using UnityEngine;
[Serializable]
public class PlayerData 
{
    [field: SerializeField] public PlayerSkin Skin { get; private set; }
    [field: SerializeField] public PlayerInput Input { get; private set; }
}
