using Assets.Scripts.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zenject;
public class EventBus : IInitializable, IDisposable
{
    private readonly Dictionary<Type, List<EventListener>> _listeners = new Dictionary<Type, List<EventListener>>();

    private readonly Dictionary<Type, List<IGameEvent>> _stickyEvents = new Dictionary<Type, List<IGameEvent>>();

   
    //<T> ensures type safety, e.g., only GameEvent<int> goes to an int listener.

    //owner is the object subscribing.

    //callback is what to execute when event fires.

    //priority determines event order. Higher = earlier.
     
    public void Subscribe<T>(object owner, Action<T> callback, int priority = 0) where T : IGameEvent
    {

    }




    public void Initialize()
    {
        throw new NotImplementedException();
    }
    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
