using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueNode
{
    public string nodeId;
    public string speakerId;
    public string dialogueText;
    public List<DialogueResponse> responses = new List<DialogueResponse>();
    public List<DialogueCondition> conditions = new List<DialogueCondition>();
    public List<DialogueAction> onEnterActions = new List<DialogueAction>();
}

[System.Serializable]
public class DialogueResponse
{
    public string responseText;
    public string nextNodeId;
    public List<DialogueCondition> conditions = new List<DialogueCondition>();
    public List<DialogueAction> actions = new List<DialogueAction>();
}

[System.Serializable]
public class DialogueCondition
{
    public string conditionType; // "has_item", "relationship", "global_var", etc.
    public string target;
    public object requiredValue;
    public ComparisonType comparison = ComparisonType.Equals;
}

[System.Serializable]
public class DialogueAction
{
    public string actionType; // "set_global_var", "set_npc_var", "change_relationship", etc.
    public string target;
    public object value;
}

public enum ComparisonType
{
    Equals,
    GreaterThan,
    LessThan,
    GreaterOrEqual,
    LessOrEqual,
    NotEqual
}