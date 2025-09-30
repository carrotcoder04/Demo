public class NetworkClientConfig
{
    public int SimulatedPing { get; set; } = 10;
    public bool EnablePrediction { get; set; }
    public bool EnableReconciliation { get; set; }
    public bool EnableInterpolation { get; set; }
}
