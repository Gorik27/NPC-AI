using System.Collections.Generic;
using UnityEngine;

public class PatrolNode : BaseNode
{
    [SerializeField] private List<Vector3> patrolPoints = new List<Vector3>();
    [SerializeField] private float waitTimeAtPoints = 2f;
    [SerializeField] private bool loopPatrol = true;
    
    private int currentPointIndex = 0;
    private MoveToNode moveToNode;
    private WaitNode waitNode;
    private SequenceNode patrolSequence;
    private bool isPatrolling = false;

    private void Awake()
    {
        // Create child nodes programmatically
        moveToNode = gameObject.AddComponent<MoveToNode>();
        waitNode = gameObject.AddComponent<WaitNode>();
        
        patrolSequence = gameObject.AddComponent<SequenceNode>();
        patrolSequence.AddChild(moveToNode);
        patrolSequence.AddChild(waitNode);
    }

    public override NodeStatus Evaluate()
    {
        if (patrolPoints.Count == 0)
        {
            Debug.LogWarning("No patrol points set!");
            status = NodeStatus.Failure;
            return status;
        }

        if (!started)
        {
            started = true;
            isPatrolling = true;
            SetupNextPatrolPoint();
        }

        // Evaluate the current patrol sequence (move -> wait)
        NodeStatus sequenceStatus = patrolSequence.Evaluate();

        if (sequenceStatus == NodeStatus.Success)
        {
            // Move to next point
            if (!MoveToNextPoint())
            {
                // No more points
                status = NodeStatus.Success;
                return status;
            }
            
            // Reset sequence for next point
            patrolSequence.ResetNode();
            sequenceStatus = NodeStatus.Running;
        }

        status = sequenceStatus;
        return status;
    }

    private bool MoveToNextPoint()
    {
        currentPointIndex++;
        
        if (currentPointIndex >= patrolPoints.Count)
        {
            if (loopPatrol)
            {
                currentPointIndex = 0;
            }
            else
            {
                // Patrol completed
                isPatrolling = false;
                return false;
            }
        }
        
        SetupNextPatrolPoint();
        return true;
    }

    private void SetupNextPatrolPoint()
    {
        if (currentPointIndex < patrolPoints.Count)
        {
            moveToNode.SetTargetPosition(patrolPoints[currentPointIndex]);
            
            // Set wait duration directly on the WaitNode component
            WaitNode waitComponent = waitNode.GetComponent<WaitNode>();
            if (waitComponent != null)
            {
                waitComponent.SetWaitDuration(waitTimeAtPoints);
            }
            
            Debug.Log($"{gameObject.name} patrolling to point {currentPointIndex + 1}/{patrolPoints.Count}");
        }
    }

    public override void ResetNode()
    {
        base.ResetNode();
        currentPointIndex = 0;
        isPatrolling = false;
        if (patrolSequence != null)
            patrolSequence.ResetNode();
    }

    public void AddPatrolPoint(Vector3 point)
    {
        patrolPoints.Add(point);
    }

    public void SetPatrolPoints(List<Vector3> points)
    {
        patrolPoints = new List<Vector3>(points);
    }

    public void ClearPatrolPoints()
    {
        patrolPoints.Clear();
    }

    // Add this method to set wait duration
    public void SetWaitDuration(float duration)
    {
        waitTimeAtPoints = duration;
    }
}