using UnityEngine;
using UnityEngine.AI;

public class MoveToNode : BaseNode
{
    [SerializeField] private Vector3 targetPosition;
    [SerializeField] private float stoppingDistance = 1f;
    [SerializeField] private string positionKey = ""; // Optional: get position from blackboard

    private NavMeshAgent navMeshAgent;
    private bool isMoving = false;

    public override NodeStatus Evaluate()
    {
        if (!started)
        {
            started = true;
            status = NodeStatus.Running;
            
            navMeshAgent = GetNavMeshAgent();
            if (navMeshAgent == null)
            {
                status = NodeStatus.Failure;
                return status;
            }

            // Get target position (could be from blackboard or serialized field)
            Vector3 movePosition = targetPosition;
            
            // Set destination
            navMeshAgent.SetDestination(movePosition);
            navMeshAgent.isStopped = false;
            isMoving = true;
            
            Debug.Log($"{gameObject.name} moving to {movePosition}");
        }

        if (isMoving)
        {
            // Check if we've reached the destination
            if (!navMeshAgent.pathPending && 
                navMeshAgent.remainingDistance <= stoppingDistance && 
                (!navMeshAgent.hasPath || navMeshAgent.velocity.sqrMagnitude == 0f))
            {
                isMoving = false;
                status = NodeStatus.Success;
                Debug.Log($"{gameObject.name} reached destination");
                return status;
            }
            
            // Still moving
            status = NodeStatus.Running;
            return status;
        }

        status = NodeStatus.Success;
        return status;
    }

    public override void ResetNode()
    {
        base.ResetNode();
        isMoving = false;
        if (navMeshAgent != null)
        {
            navMeshAgent.isStopped = true;
        }
    }

    public void SetTargetPosition(Vector3 position)
    {
        targetPosition = position;
    }
}