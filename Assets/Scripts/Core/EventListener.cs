using System;

namespace Assets.Scripts.Core
{
    public class EventListener 
    {

        public WeakReference OwnerRef { get; }
        public int Priority { get; }
        public Action<IGameEvent> Callback { get; }


        public EventListener(object owner, Action<IGameEvent> callback, int priority)
        {
            OwnerRef = new WeakReference(owner);
            Callback = callback;
            Priority = priority;
        }


        public bool IsAlive => OwnerRef.IsAlive;
        public object Target => OwnerRef.Target;
    }
}