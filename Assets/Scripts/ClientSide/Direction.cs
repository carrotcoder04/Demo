using UnityEngine;
public struct Direction
{
    public DirectionX DirX { get; private set; }
    public DirectionY DirY { get; private set; }
    public Direction(DirectionX dirX, DirectionY dirY)
    {
        DirX = dirX;
        DirY = dirY;
    }
    public Vector2 ToVector2()
    {
        return new Vector2((float)DirX,(float)DirY);
    }
    public bool IsEmpty()
    {
        return (DirX == DirectionX.None && DirY == DirectionY.None);
    }
    public override string ToString()
    {
        return $"X: {DirX}, Y: {DirY}";
    }
}
public enum DirectionX : sbyte
{
    None = 0,
    Left = -1,
    Right = 1,
}
public enum DirectionY : sbyte
{
    None = 0,
    Up = 1,
    Down = -1
}