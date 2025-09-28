using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "DefaultConfig", menuName = "Create DefaultConfig")]
public class Config : ScriptableObject
{
    [field: SerializeField]
    [field: Range(0,100)]
    public float FOV { get; private set; }
    [field: SerializeField]
    [field: Range(1, 120)]
    public int ServerFPS { get; private set; }
    [field: SerializeField]
    [field: Range(0, 10)]
    public int InitPlayer { get; private set; }
}
