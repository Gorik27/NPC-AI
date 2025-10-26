using System;
using System.Collections.Generic;
using UnityEngine;

public class EventSystem : MonoBehaviour
{
    private static EventSystem _instance;
    public static EventSystem Instance => _instance;

    private Dictionary<string, Action<object>> eventListeners = new Dictionary<string, Action<object>>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Subscribe(string eventName, Action<object> listener)
    {
        if (!eventListeners.ContainsKey(eventName))
            eventListeners[eventName] = null;

        eventListeners[eventName] += listener;
    }

    public void Unsubscribe(string eventName, Action<object> listener)
    {
        if (eventListeners.ContainsKey(eventName))
            eventListeners[eventName] -= listener;
    }

    public void TriggerEvent(string eventName, object data = null)
    {
        if (eventListeners.ContainsKey(eventName))
            eventListeners[eventName]?.Invoke(data);
    }
}