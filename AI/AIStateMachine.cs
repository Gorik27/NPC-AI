using System;
using System.Collections;
using UnityEngine;

public class AIStateMachine : MonoBehaviour
{
    [SerializeField] private AIState currentState = AIState.Idle;
    [SerializeField] private AIState previousState = AIState.Idle;
    
    public event Action<AIState, AIState> OnStateChanged;

    public AIState CurrentState => currentState;
    public AIState PreviousState => previousState;

    public void ChangeState(AIState newState)
    {
        if (currentState == newState) return;

        previousState = currentState;
        currentState = newState;
        
        OnStateChanged?.Invoke(previousState, currentState);
        EventSystem.Instance.TriggerEvent($"NPC_{gameObject.name}_StateChanged", 
            new { from = previousState, to = currentState });
    }

    public void RevertToPreviousState()
    {
        ChangeState(previousState);
    }
}