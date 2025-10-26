using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scenario : MonoBehaviour
{
    public string scenarioId;
    public string description;
    public List<string> participatingNPCs = new List<string>();
    public List<ScenarioAction> actions = new List<ScenarioAction>(); // This now refers to the base ScenarioAction class
    
    public event Action<Scenario> OnScenarioCompleted;
    
    private int currentActionIndex = 0;
    private Dictionary<string, NPCBrain> participants = new Dictionary<string, NPCBrain>();

    public virtual bool CanExecute()
    {
        // Check if all participating NPCs are available
        foreach (string npcId in participatingNPCs)
        {
            NPCBrain npc = NPCManager.Instance.GetNPC(npcId);
            if (npc == null || npc.stateMachine.CurrentState == AIState.ExecutingScenario)
                return false;
        }
        return true;
    }

    public virtual void Execute()
    {
        // Gather participants
        foreach (string npcId in participatingNPCs)
        {
            NPCBrain npc = NPCManager.Instance.GetNPC(npcId);
            if (npc != null)
            {
                participants[npcId] = npc;
                npc.InterruptForScenario(this);
            }
        }

        currentActionIndex = 0;
        ExecuteNextAction();
    }

    private void ExecuteNextAction()
    {
        if (currentActionIndex < actions.Count)
        {
            actions[currentActionIndex].Execute(OnActionCompleted);
        }
        else
        {
            CompleteScenario();
        }
    }

    private void OnActionCompleted(bool success)
    {
        if (success)
        {
            currentActionIndex++;
            ExecuteNextAction();
        }
        else
        {
            // Handle action failure
            AbortScenario();
        }
    }

    private void CompleteScenario()
    {
        // Restore NPCs to their previous states
        foreach (var participant in participants.Values)
        {
            participant.stateMachine.RevertToPreviousState();
        }
        
        OnScenarioCompleted?.Invoke(this);
    }

    private void AbortScenario()
    {
        // Clean up and abort
        CompleteScenario();
    }
}