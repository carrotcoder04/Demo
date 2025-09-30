using Message;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerController
{
    private Player player;
    private PlayerInput input;
    private Client client;
    private int MoveTick
    {
        get => player.MoveTick;
        set => player.MoveTick = value;
    }
    private List<PendingInput> pendingInputs;
    public int PlayerId => player.Id;

    public PlayerController(Player player, PlayerInput input, Client client)
    {
        this.player = player;
        this.input = input;
        this.client = client;
        pendingInputs = new List<PendingInput>();
        MoveTick = 0;
    }
    public void Update()
    {
        var dir = GetDirectionInput();
        if(dir.IsEmpty())
        {
            return;
        }
        MoveTick++;
        var deltaTime = Time.deltaTime;
        var position = Vector2.zero;
        if(client.IsPrediction)
        {
            position = player.CalculateNewPosition(dir, deltaTime);
            player.Position = position;
        }
        else
        {
            var lastPosition = client.GetLastInput().Position;
            if(lastPosition == default)
            {
                lastPosition = player.Position;
            }
            position = lastPosition + dir.ToVector2().normalized * player.Speed * deltaTime;
        }
        var moveInput = new MoveInput(MoveTick, dir, deltaTime);
        pendingInputs.Add(new PendingInput(moveInput, position));
        client.Send(MessageTag.Move, moveInput);
    }
    public void OnServerUpdatePosition(UpdatePosition update)
    {
        int index = pendingInputs.FindIndex(i => i.Input.Tick == update.Tick);
        if(index < 0)
        {
            return;
        }
        var myInput = pendingInputs[index];
        if (client.IsPrediction && client.IsReconciliation)
        {
            float distance = Vector2.Distance(myInput.Position, update.Position);
            if (distance > 0.01f)
            {
                Debug.Log($"My input: {myInput.Position} - Update: {update.Position}");
                player.Position = update.Position;
                RollbackAndRecaculate(index);
            }
        }
        else
        {
            player.Position = update.Position;
        }
        pendingInputs.RemoveRange(0, index + 1);
    }
    public void UpdatePositionOtherPlayer(Player otherPlayer, UpdatePosition update)
    {
        if (!client.IsInterpolation) 
        {
            otherPlayer.Position = update.Position;
        }
        else
        {
            var time = update.TotalTime;
            otherPlayer.MoveTo(update.Position, time);
        }
        otherPlayer.MoveTick = update.Tick;
    }
    private void RollbackAndRecaculate(int index)
    {
        Debug.Log("Rollback");
        for (int i = index + 1; i < pendingInputs.Count; i++)
        {
            var input = pendingInputs[i];
            var dir = input.Input.Direction;
            var deltaTime = input.Input.DeltaTime;
            var position = player.CalculateNewPosition(dir, deltaTime);
            player.Position = position;
            pendingInputs[i] = new PendingInput(input.Input, position);
        }
    }
    private Direction GetDirectionInput()
    {
        DirectionX x = DirectionX.None;
        DirectionY y = DirectionY.None;
        if (Input.GetKey(input.Up))
        {
            y = DirectionY.Up;
        }
        if (Input.GetKey(input.Down))
        {
            y = DirectionY.Down;
        }
        if (Input.GetKey(input.Left))
        {
            x = DirectionX.Left;
        }
        if (Input.GetKey(input.Right))
        {
            x = DirectionX.Right;
        }
        return new Direction(x, y);
    }
}