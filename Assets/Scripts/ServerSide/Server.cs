using DG.Tweening;
using Message;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class Server : MonoBehaviour
{
    private int TickPerSecond => config.TickPerSecond;
    private NetworkServerConfig config;
    public static Server Instance { get; private set; }
    public ServerWorld World { get; private set; }
    private List<Client> clients;

    private float time = 0;
    private MoveSystem moveSystem;

    public void Init(ServerWorld serverWorld, NetworkServerConfig config)
    {
        Instance = this;
        this.config = config;
        this.World = serverWorld;
        clients = new List<Client>();
        moveSystem = new MoveSystem();
    }
    public void OnClientJoin(Client client)
    {
        clients.Add(client);
        moveSystem.OnClientJoin(client);
    }
    private void Update()
    {
        float frameRate = 1f / TickPerSecond;
        if(time >= frameRate)
        {
            Tick();
            time = 0;
        }
        time += Time.deltaTime;
    }
    private void Tick()
    {
        moveSystem.Tick();
    }
    public void SendAll(MessageTag tag, Client ignore, object message)
    {
        foreach (var client in clients) 
        {
            if(client == ignore) continue;
            Send(tag, client, message);
        }
    }
    public void SendAll(MessageTag tag,object message)
    {
        foreach (var client in clients)
        {
            Send(tag, client, message);
        }
    }
    public void Send(MessageTag tag, Client target, object message)
    {
        float delay = target.Ping / 2f;
        if(delay <= 0.0001f)
        {
            target.OnReceive(tag, message);
            return;
        }
        DOVirtual.DelayedCall(delay/1000, () => 
        {
            target.OnReceive(tag, message);
        });
    }
    public void OnReceive(MessageTag tag, Client sender, object message)
    {
        if(tag == MessageTag.Move)
        {
            moveSystem.Process(sender,(MoveInput)message);
        }
    }

}
