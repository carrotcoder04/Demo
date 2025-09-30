using System;
using UnityEngine;
[Serializable]
public class PlayerInput
{
    [field: SerializeField] public KeyCode Up { get; private set; }
    [field: SerializeField] public KeyCode Down { get; private set; }
    [field: SerializeField] public KeyCode Left { get; private set; }
    [field: SerializeField] public KeyCode Right { get; private set; }
}