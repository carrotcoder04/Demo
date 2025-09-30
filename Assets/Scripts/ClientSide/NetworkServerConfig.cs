using System;

[Serializable]
public class NetworkServerConfig
{
    public int TickPerSecond { get; set; } = 10;
    public NetworkServerConfig(int tickPerSecond)
    {
        TickPerSecond = tickPerSecond;
    }
}