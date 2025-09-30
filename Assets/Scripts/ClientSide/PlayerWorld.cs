using UnityEngine;

public class PlayerWorld : World
{
    private Player main;
    [SerializeField] private Client client;
    public Client Client => client;
    private PlayerController playerController;
    private int moveTick = 0;
    public void Init(Player main, NetworkClientConfig netClientConfig, PlayerInput input, int layer)
    {
        this.main = main;
        SetLayer(layer);
        main.gameObject.SetLayerRecursively(Layer);
        main.SetParent(transform);
        playerController = new PlayerController(main, input, client);
        client.Init(netClientConfig, this,playerController);
    }
    private void Update()
    {
        playerController.Update();
    }
}
