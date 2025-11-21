
using UnityEngine;
using UnityEngine.Events;

public class BaseEventSO<T> : ScriptableObject
{
    [TextArea]
    public string description;

    public UnityAction<T> OnEventRaised;

    public string lastSender;

    public void RaiseEvent(T item, object sender)
    {
        OnEventRaised?.Invoke(item);
        lastSender = sender.ToString();
    }

}
