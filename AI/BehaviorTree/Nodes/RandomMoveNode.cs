using UnityEngine;

public class RandomMoveNode : BaseNode
{
    public float wanderRadius = 10f;
    
    private Vector3 targetPosition;
    private bool isMoving = false;

    public override NodeStatus Evaluate()
    {
        NPCBrain npc = GetNPCBrain();
        
        if (npc == null) return NodeStatus.Failure;

        if (!isMoving)
        {
            // Find a random position
            Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
            randomDirection.y = 0;
            targetPosition = npc.transform.position + randomDirection;
            
            // Move to position
            npc.MoveToLocation(targetPosition, OnArrival);
            isMoving = true;
            return NodeStatus.Running;
        }

        return NodeStatus.Running;
    }

    private void OnArrival()
    {
        isMoving = false;
        status = NodeStatus.Success;
    }
}