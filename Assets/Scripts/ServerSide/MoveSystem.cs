using System.Collections.Generic;
using System.Linq;
using Message;
public class MoveSystem
{
    private List<MoveProcess> moveProcesses;
    public MoveSystem()
    {
        moveProcesses = new List<MoveProcess>();
    }
    public void OnClientJoin(Client client)
    {
        moveProcesses.Add(new MoveProcess(client));
    }
    public void Process(Client client, MoveInput moveInput)
    {
        var process = moveProcesses.FirstOrDefault(p => p.Client == client);
        process.ProcessInput(moveInput);
    }
    public void Tick()
    {
        var packet = new List<UpdatePosition>(moveProcesses.Count);
        foreach (var moveProcess in moveProcesses)
        {
           packet.Add(moveProcess.GetUpdatePosition());
           moveProcess.ResetTime();
        }
        Server.Instance.SendAll(MessageTag.UpdatePosition, packet);
    }
}