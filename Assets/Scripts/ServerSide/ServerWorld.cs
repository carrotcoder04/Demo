using System;
using UnityEngine;

public class ServerWorld : World
{
    [SerializeField] private Server server;

    public void Init(string name, int layer, NetworkServerConfig serverConfig)
    {
        this.name = name;
        SetLayer(layer);
        server.Init(this,serverConfig);
    }
}
