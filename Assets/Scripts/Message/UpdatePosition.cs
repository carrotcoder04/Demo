using UnityEngine;
namespace Message
{
    public struct UpdatePosition
    {
        public int Tick { get; private set; }
        public int PlayerId { get; private set; }
        public Vector2 Position { get; private set; }
        public float TotalTime { get; private set; }
        public UpdatePosition(int tick, int playerId, Vector2 position,float totalTime)
        {
            Tick = tick;
            PlayerId = playerId;
            Position = position;
            TotalTime = totalTime;
        }
    }
}