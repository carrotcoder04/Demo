using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform tf;
    [SerializeField] private Canvas canvas;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private float speed;
    public float Speed => speed;
    public int Id { get; private set; }
    private PlayerSkin skin;
    private string playerName;
    private World world;
    public Vector2 Position { get => tf.position; set => tf.position = value; }
    public int MoveTick { get; set; }
    private Tween moveTween;
    public void Init(int id, PlayerSkin skin,World world, string name)
    {
        Id = id;
        this.skin = skin;
        playerName = name;
        spriteRenderer.color = skin.Color;
        this.name = name;
        this.world = world;
        nameText.text = name;
        canvas.worldCamera = world.Camera;
    }
    public Player Clone(World target)
    {
        var player = Instantiate(this);
        player.Init(Id,skin,target,playerName);
        return player;
    }
    public void SetParent(Transform transform)
    {
        tf.SetParent(transform);
    }
    public Vector2 CalculateNewPosition(Direction dir ,float deltaTime)
    {
        return Position + dir.ToVector2().normalized * Speed * deltaTime;
    }

    public void MoveTo(Vector2 position, float duration)
    {
        moveTween?.Kill();
        moveTween = tf.DOMove(position, duration).SetEase(Ease.Linear);
    }
}
