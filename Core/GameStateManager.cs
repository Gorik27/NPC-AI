using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameState
{
    public Dictionary<string, object> globalVariables = new Dictionary<string, object>();
    public Dictionary<string, NPCData> npcStates = new Dictionary<string, NPCData>();
    public Dictionary<string, List<string>> conversationHistory = new Dictionary<string, List<string>>();
}

[System.Serializable]
public class NPCData
{
    public string npcId;
    public Dictionary<string, object> variables = new Dictionary<string, object>();
    public List<string> knownFacts = new List<string>();
    public RelationshipData relationships = new RelationshipData();
}

[System.Serializable]
public class RelationshipData
{
    public Dictionary<string, int> relationships = new Dictionary<string, int>();
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }
    
    [SerializeField] private GameState currentState = new GameState();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetGlobalVariable(string key, object value) => currentState.globalVariables[key] = value;
    public object GetGlobalVariable(string key) => currentState.globalVariables.ContainsKey(key) ? currentState.globalVariables[key] : null;

    public void SetNPCVariable(string npcId, string key, object value)
    {
        if (!currentState.npcStates.ContainsKey(npcId))
            currentState.npcStates[npcId] = new NPCData { npcId = npcId };
        
        currentState.npcStates[npcId].variables[key] = value;
    }

    public object GetNPCVariable(string npcId, string key)
    {
        if (currentState.npcStates.ContainsKey(npcId) && currentState.npcStates[npcId].variables.ContainsKey(key))
            return currentState.npcStates[npcId].variables[key];
        return null;
    }

    public void AddConversationRecord(string npcId, string dialogue)
    {
        if (!currentState.conversationHistory.ContainsKey(npcId))
            currentState.conversationHistory[npcId] = new List<string>();
        
        currentState.conversationHistory[npcId].Add(dialogue);
    }

    public NPCData GetNPCData(string npcId)
{
    if (currentState.npcStates.ContainsKey(npcId))
        return currentState.npcStates[npcId];
    return null;
}

public List<string> GetConversationHistory(string npcId)
{
    if (currentState.conversationHistory.ContainsKey(npcId))
        return currentState.conversationHistory[npcId];
    return new List<string>();
}
}