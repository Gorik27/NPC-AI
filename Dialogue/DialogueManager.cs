using System.Collections.Generic;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    
    private Dictionary<string, DialogueTree> dialogueTrees = new Dictionary<string, DialogueTree>();
    private NPCBrain currentSpeaker;
    private DialogueTree currentDialogue;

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

    public void LoadDialogueTree(string treeId, TextAsset jsonFile)
    {
        DialogueTree tree = JsonUtility.FromJson<DialogueTree>(jsonFile.text);
        tree.Initialize(); // Initialize the node dictionary
        dialogueTrees[treeId] = tree;
    }

    private void Start()
{
    // Load test dialogue
    TextAsset dialogueJson = Resources.Load<TextAsset>("Dialogues/greeting");
    if (dialogueJson != null)
    {
        LoadDialogueTree("greeting_dialogue", dialogueJson);
    }
}

    public bool StartDialogue(string treeId, NPCBrain speaker, NPCBrain listener = null)
    {
        if (!dialogueTrees.ContainsKey(treeId)) 
        {
            Debug.LogWarning($"Dialogue tree {treeId} not found!");
            return false;
        }

        currentDialogue = dialogueTrees[treeId];
        currentSpeaker = speaker;

        // Set up dialogue participants
        currentDialogue.SetParticipants(speaker, listener);
        
        // Check conditions and start from valid root node
        DialogueNode startNode = currentDialogue.GetValidStartNode();
        if (startNode != null)
        {
            speaker.stateMachine.ChangeState(AIState.Conversing);
            if (listener != null) 
                listener.stateMachine.ChangeState(AIState.Conversing);
            
            DisplayNode(startNode);
            return true;
        }

        Debug.LogWarning($"No valid start node found for dialogue tree {treeId}");
        return false;
    }

    private void DisplayNode(DialogueNode node)
    {
        // Execute node entry actions
        foreach (var action in node.onEnterActions)
        {
            ExecuteDialogueAction(action);
        }

        // Show dialogue UI (you'll implement this based on your UI system)
        Debug.Log($"[DIALOGUE] {node.speakerId}: {node.dialogueText}");
        
        // Show available responses
        int responseIndex = 0;
        foreach (var response in node.responses)
        {
            if (CheckConditions(response.conditions))
            {
                Debug.Log($"[RESPONSE {responseIndex}] {response.responseText}");
                responseIndex++;
            }
        }

        // For now, automatically select first valid response
        // In your actual implementation, you'd wait for player input
        if (responseIndex > 0)
        {
            // Auto-select first response for testing
            SelectResponse(0);
        }
        else
        {
            EndDialogue();
        }
    }

    private void SelectResponse(int responseIndex)
    {
        // Implementation for selecting a response
        // This would be called from your UI system
    }

    private void EndDialogue()
    {
        if (currentSpeaker != null)
            currentSpeaker.stateMachine.ChangeState(AIState.Idle);
        
        // Trigger dialogue completion event
        EventSystem.Instance.TriggerEvent($"Dialogue_Complete_{currentDialogue.treeId}", null);
        currentDialogue = null;
        currentSpeaker = null;
    }

    private bool CheckConditions(List<DialogueCondition> conditions)
    {
        foreach (var condition in conditions)
        {
            if (!EvaluateCondition(condition)) return false;
        }
        return true;
    }

    private bool EvaluateCondition(DialogueCondition condition)
    {
        // Implement condition evaluation based on game state
        object currentValue = GameStateManager.Instance.GetGlobalVariable(condition.target);
        
        switch (condition.comparison)
        {
            case ComparisonType.Equals:
                return currentValue?.Equals(condition.requiredValue) ?? false;
            case ComparisonType.NotEqual:
                return !currentValue?.Equals(condition.requiredValue) ?? true;
            // Implement other comparison types as needed
            default:
                Debug.LogWarning($"Unsupported comparison type: {condition.comparison}");
                return false;
        }
    }

    private void ExecuteDialogueAction(DialogueAction action)
    {
        switch (action.actionType)
        {
            case "set_global_var":
                GameStateManager.Instance.SetGlobalVariable(action.target, action.value);
                break;
            case "set_npc_var":
                GameStateManager.Instance.SetNPCVariable(currentSpeaker.npcId, action.target, action.value);
                break;
            case "add_relationship":
                // Implement relationship changes
                break;
            default:
                Debug.LogWarning($"Unknown dialogue action: {action.actionType}");
                break;
        }
    }
}