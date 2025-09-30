using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private Menu menu;
    [SerializeField] private PlayerWorld playerWorldPrefab;
    [SerializeField] private ServerWorld serverWorldPrefab;
    [SerializeField] private Config config;
    private List<World> Worlds = new List<World>();
    [SerializeField] private Player playerPrefab;
    [SerializeField] private SectionHeader headerPrefab;
    [SerializeField] private Transform headerGroup;
    private int id = 0;
    private void Awake()
    {
        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);
        DOTween.SetTweensCapacity(500, 500);
        var world = Instantiate(serverWorldPrefab);
        var header = Instantiate(headerPrefab, headerGroup);
        header.SetTitle("Server");
        var serverNetworkConfig = new NetworkServerConfig(config.ServerTickPerSecond);
        menu.Init(config.FOV, serverNetworkConfig);
        world.Init("Server World", LayerMask.NameToLayer("Server"), serverNetworkConfig);
        Worlds.Add(world);
        var initPlayer = config.InitPlayer;
        for (int i = 0; i < initPlayer.Length; i++)
        {
            id++;
            var (w, player) = NewPlayerWorld(id, initPlayer[i]);
            Worlds.Add(w);
            AddCurrentPlayerToNewWorld(w);
            OnPlayerJoin(player, w);
            Server.Instance.OnClientJoin(w.Client);
        }
        ArrangeWorld();
        menu.UpdateCamera();
    }
    private void AddCurrentPlayerToNewWorld(World newWorld)
    {
        foreach (var world in Worlds) 
        {
            if(world == newWorld) continue;
            var players = world.Players.Select(p => p.Clone(newWorld));
            foreach(var player in players)
            {
                newWorld.AddPlayer(player);
            }
        }
    }
    private void OnPlayerJoin(Player player,World ignore)
    {
        foreach (var world in Worlds)
        {
            if (world == ignore) continue;
            var newPlayer = player.Clone(world);
            world.AddPlayer(newPlayer);
        }
    }
    private void ArrangeWorld()
    {
        var cams = GetCameras();
        var n = cams.Count;
        for (int i = 0; i < cams.Count; i++)
        {
            var cam = cams[i];
            cam.rect = new Rect(0, (float)(n - i - 1) / n, 1, 1f / n);
        }
    }
    private (PlayerWorld,Player) NewPlayerWorld(int id,PlayerData data)
    {
        var world = Instantiate(playerWorldPrefab);
        world.name = $"Player World {id}";
        var player = Instantiate(playerPrefab);
        var name = $"Player {id}";
        player.Init(id,data.Skin,world,name);
        var layer = LayerMask.NameToLayer($"Player{id}");
        var netClientConfig = new NetworkClientConfig();
        menu.CreateWindow(name,netClientConfig);
        world.Init(player,netClientConfig,data.Input,layer);
        var header = Instantiate(headerPrefab,headerGroup);
        header.SetTitle(name);
        return (world,player);
    }
    public List<Camera> GetCameras()
    {
        return Worlds.Select(w => w.Camera).ToList();
    }
}
