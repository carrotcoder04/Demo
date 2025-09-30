using Message;
using System;
public class MoveProcess
{
    private int MoveTick
    {
        get => player.MoveTick;
        set => player.MoveTick = value;
    }
    public Client Client { get; private set; }
    private Player player;
    private float totalTime = 0;
    public MoveProcess(Client client)
    {
        Client = client;
        player = client.GetPlayerInWorld(Server.Instance.World);
    }
    public void ProcessInput(MoveInput moveInput)
    {
        this.MoveTick = Math.Max(MoveTick, moveInput.Tick);
        var dir = moveInput.Direction;
        var deltaTime = moveInput.DeltaTime;
        var position = player.CalculateNewPosition(dir, deltaTime);
        player.Position = position;
        totalTime += deltaTime;
    }
    public UpdatePosition GetUpdatePosition()
    {
        return new UpdatePosition(MoveTick, player.Id, player.Position,totalTime);
    }
    public void ResetTime()
    {
        totalTime = 0;
    }
}