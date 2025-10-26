using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueTree
{
    public string treeId;
    public string startNodeId;
    public List<DialogueNode> nodes = new List<DialogueNode>();

    private Dictionary<string, DialogueNode> nodeDictionary = new Dictionary<string, DialogueNode>();
    private NPCBrain speaker;
    private NPCBrain listener;

    public void Initialize()
    {
        nodeDictionary.Clear();
        foreach (var node in nodes)
        {
            nodeDictionary[node.nodeId] = node;
        }
    }

    public void SetParticipants(NPCBrain speaker, NPCBrain listener)
    {
        this.speaker = speaker;
        this.listener = listener;
    }

    public DialogueNode GetValidStartNode()
    {
        // For now, return the node with the startNodeId
        // You can extend this to check conditions on start nodes
        if (nodeDictionary.ContainsKey(startNodeId))
        {
            return nodeDictionary[startNodeId];
        }
        return null;
    }

    public DialogueNode GetNode(string nodeId)
    {
        if (nodeDictionary.ContainsKey(nodeId))
            return nodeDictionary[nodeId];
        return null;
    }
}