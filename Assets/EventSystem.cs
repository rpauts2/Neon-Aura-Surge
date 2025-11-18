using UnityEngine;
using System.Collections.Generic;

public class GameEvents : MonoBehaviour
{
    private static GameEvents _instance;
    public static GameEvents Instance => _instance;

    private Dictionary<string, UnityEngine.Events.UnityEvent> eventDictionary;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
        eventDictionary = new Dictionary<string, UnityEngine.Events.UnityEvent>();
    }

    public static void StartListening(string eventName, UnityEngine.Events.UnityAction listener)
    {
        if (Instance.eventDictionary.TryGetValue(eventName, out UnityEngine.Events.UnityEvent thisEvent))
        {
            thisEvent.AddListener(listener);
        }
        else
        {
            thisEvent = new UnityEngine.Events.UnityEvent();
            thisEvent.AddListener(listener);
            Instance.eventDictionary.Add(eventName, thisEvent);
        }
    }

    public static void StopListening(string eventName, UnityEngine.Events.UnityAction listener)
    {
        if (_instance == null) return;
        if (Instance.eventDictionary.TryGetValue(eventName, out UnityEngine.Events.UnityEvent thisEvent))
        {
            thisEvent.RemoveListener(listener);
        }
    }

    public static void TriggerEvent(string eventName)
    {
        if (Instance.eventDictionary.TryGetValue(eventName, out UnityEngine.Events.UnityEvent thisEvent))
        {
            thisEvent.Invoke();
        }
    }
}