using DG.Tweening;
using Message;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Client : MonoBehaviour
{
    private PlayerWorld world;
    private PlayerController playerController;
    public int Ping => config.SimulatedPing;
    public bool IsInterpolation => config.EnableInterpolation;
    public bool IsPrediction => config.EnablePrediction;
    public bool IsReconciliation => config.EnableReconciliation;
    public int PlayerId => playerController.PlayerId;
    private List<PendingInput> myInputs;
    private NetworkClientConfig config;
    public void Init(NetworkClientConfig config, PlayerWorld world, PlayerController playerController)
    {
        this.world = world;
        this.config = config;
        this.playerController = playerController;
        myInputs = new List<PendingInput>();
    }
    public PendingInput GetLastInput()
    {
        if(myInputs.Count == 0)
        {
            return default;
        }
        return myInputs[myInputs.Count - 1];
    }
    public void Send(MessageTag tag, object message)
    {
        float delay = Ping / 2f;
        if(delay <= 0.0001f)
        {
            Server.Instance.OnReceive(tag, this, message);
            return;
        }
        DOVirtual.DelayedCall(delay/1000, () => { 
            Server.Instance.OnReceive(tag,this,message);
        });
    }
    public void OnReceive(MessageTag tag, object message) 
    {
        if(tag == MessageTag.UpdatePosition)
        {
            var listUpdate = (List<UpdatePosition>)message;
            foreach (var update in listUpdate) 
            { 
                if(update.PlayerId == playerController.PlayerId)
                {
                    playerController.OnServerUpdatePosition(update);
                    continue;
                }
                var otherPlayer = GetPlayerInWorld(update.PlayerId,world);
                if(otherPlayer == null)
                {
                    Debug.LogError("Error 2");
                    continue;
                }
                playerController.UpdatePositionOtherPlayer(otherPlayer,update);
            }
        }
    }
    private Player GetPlayerInWorld(int playerId, World world)
    {
        return world.Players.FirstOrDefault(p => p.Id == playerId);
    }
    public Player GetPlayerInWorld(World world)
    {
        var id = PlayerId;
        return world.Players.FirstOrDefault(p => p.Id == id);
    }
   
}
