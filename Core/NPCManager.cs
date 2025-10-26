using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public static NPCManager Instance { get; private set; }

    private Dictionary<string, NPCBrain> npcRegistry = new Dictionary<string, NPCBrain>();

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

    public void RegisterNPC(NPCBrain npc)
    {
        if (!npcRegistry.ContainsKey(npc.npcId))
        {
            npcRegistry[npc.npcId] = npc;
            Debug.Log($"Registered NPC: {npc.npcId}");
        }
        else
        {
            Debug.LogWarning($"NPC with ID {npc.npcId} already registered!");
        }
    }

    public void UnregisterNPC(NPCBrain npc)
    {
        if (npcRegistry.ContainsKey(npc.npcId))
        {
            npcRegistry.Remove(npc.npcId);
        }
    }

    public NPCBrain GetNPC(string npcId)
    {
        if (npcRegistry.ContainsKey(npcId))
            return npcRegistry[npcId];
        return null;
    }

    public List<NPCBrain> GetNPCsInRadius(Vector3 position, float radius)
    {
        List<NPCBrain> npcsInRadius = new List<NPCBrain>();
        
        foreach (var npc in npcRegistry.Values)
        {
            if (Vector3.Distance(position, npc.transform.position) <= radius)
            {
                npcsInRadius.Add(npc);
            }
        }

        return npcsInRadius;
    }

    public List<NPCBrain> GetAllNPCs()
    {
        return new List<NPCBrain>(npcRegistry.Values);
    }
}