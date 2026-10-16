using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Core
{
   // (Generic wrapper)
    public class GameEvent<T> : IGameEvent
    {

        public T Value { get; }
        public GameEvent(T value) { Value = value; }
    }
}