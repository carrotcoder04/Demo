namespace Message
{
    public struct MoveInput
    {
        public int Tick { get; private set; }
        public Direction Direction { get; private set; }
        public float DeltaTime { get; private set; }
        public MoveInput(int tick, Direction direction, float deltaTime)
        {
            Tick = tick;
            Direction = direction;
            DeltaTime = deltaTime;
        }
    }
}