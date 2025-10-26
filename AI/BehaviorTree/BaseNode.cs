using UnityEngine;

public enum NodeStatus
{
    Success,
    Failure,
    Running
}

public abstract class BaseNode : MonoBehaviour
{
    [HideInInspector] public NodeStatus status = NodeStatus.Running;
    [HideInInspector] public bool started = false;
    
    public abstract NodeStatus Evaluate();
    
    public virtual void ResetNode()
    {
        started = false;
        status = NodeStatus.Running;
    }
    
    protected NPCBrain GetNPCBrain() => GetComponent<NPCBrain>();
    protected UnityEngine.AI.NavMeshAgent GetNavMeshAgent() => GetComponent<UnityEngine.AI.NavMeshAgent>();
}