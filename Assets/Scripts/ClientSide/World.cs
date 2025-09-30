using System.Collections.Generic;
using UnityEngine;

public class World : MonoBehaviour
{
    public int Layer { get; private set; }
    [field: SerializeField] public Camera Camera { get; private set; }
    public List<Player> Players { get; private set; } = new List<Player>();
    public void SetLayer(int layer)
    {
        this.Layer = layer;
        gameObject.SetLayerRecursively(layer);
        Camera.cullingMask = 1 << layer;
    }
    public void AddPlayer(Player player)
    {
        player.gameObject.SetLayerRecursively(Layer);
        player.SetParent(transform);
        Players.Add(player);
    }
}
