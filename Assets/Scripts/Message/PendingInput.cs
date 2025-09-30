using UnityEngine;
namespace Message
{
    public struct PendingInput
    {
        public MoveInput Input { get; private set; }
        public Vector2 Position { get; private set; }
        public PendingInput(MoveInput input, Vector2 position)
        {
            Input = input;
            Position = position;
        }
        public override string ToString()
        {
            return $"Tick: {Input.Tick}, Direction: {Input.Direction}, Position: {Position}";
        }
    }
}