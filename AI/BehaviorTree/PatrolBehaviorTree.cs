using UnityEngine;
using System.Collections.Generic;

public class PatrolBehaviorTree : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private List<GameObject> patrolPointsObj = new List<GameObject>();
    [SerializeField] private float waitTimeAtPoints = 3f;
    [SerializeField] private bool interruptibleByNeeds = true;

    private BehaviorTree behaviorTree;
    private PatrolNode patrolNode;
    private SelectorNode rootSelector;
    private SequenceNode needSequence;
    private List<Vector3> patrolPoints;

    public void Enable()
    {
        Debug.Log("PBT enabled");
        this.enabled = true;
        Awake();
    }

    public void Disable()
    {
        Debug.Log("PBT disabled");
        this.enabled = false;
    }

    private void Awake()
    {
        if (!this.enabled) return;
        behaviorTree = GetComponent<BehaviorTree>();
        if (behaviorTree == null)
        {
            behaviorTree = gameObject.AddComponent<BehaviorTree>();
        }

        BuildBehaviorTree();
    }

    private void Start()
    {
        if (!this.enabled) return;
        // Start the behavior tree
        if (behaviorTree != null)
        {
            behaviorTree.StartTree();
        }
    }

    private void BuildBehaviorTree()
    {
        if (!this.enabled) return;
        // Create the root selector
        rootSelector = gameObject.AddComponent<SelectorNode>();

        if (interruptibleByNeeds)
        {
            // Create need checking sequence
            needSequence = gameObject.AddComponent<SequenceNode>();
            
            // Add condition node for critical needs
            HasCriticalNeedNode needCheckNode = gameObject.AddComponent<HasCriticalNeedNode>();
            needSequence.AddChild(needCheckNode);
            
            // TODO: Add satisfy need action node here
            // For now, we'll just use a wait node as placeholder
            WaitNode satisfyNeedNode = gameObject.AddComponent<WaitNode>();
            satisfyNeedNode.SetWaitDuration(5f); // Simulate taking time to satisfy need
            needSequence.AddChild(satisfyNeedNode);
            
            rootSelector.AddChild(needSequence);
        }
        int n = patrolPointsObj.Count;
        patrolPoints = new List<Vector3>();
        for (int i = 0; i<n; i++){
            patrolPoints.Add( patrolPointsObj[i].transform.position);
        }
        
        // Create patrol node
        patrolNode = gameObject.AddComponent<PatrolNode>();
        patrolNode.SetPatrolPoints(patrolPoints);
        
        // Set wait duration using the new method
        patrolNode.SetWaitDuration(waitTimeAtPoints);
        
        rootSelector.AddChild(patrolNode);

        // Set the root node
        behaviorTree.SetRootNode(rootSelector);
    }

    public void SetPatrolPoints(List<Vector3> points)
    {
        patrolPoints = new List<Vector3>(points);
        if (patrolNode != null)
        {
            patrolNode.SetPatrolPoints(patrolPoints);
        }
    }

    public void AddPatrolPoint(Vector3 point)
    {
        patrolPoints.Add(point);
        if (patrolNode != null)
        {
            patrolNode.AddPatrolPoint(point);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw patrol points in scene view
        Gizmos.color = Color.yellow;
        foreach (Vector3 point in patrolPoints)
        {
            Gizmos.DrawWireSphere(point, 0.5f);
        }

        // Draw lines between patrol points
        Gizmos.color = Color.white;
        for (int i = 0; i < patrolPoints.Count; i++)
        {
            if (i < patrolPoints.Count - 1)
            {
                Gizmos.DrawLine(patrolPoints[i], patrolPoints[i + 1]);
            }
            else if (patrolPoints.Count > 1)
            {
                Gizmos.DrawLine(patrolPoints[i], patrolPoints[0]);
            }
        }
    }
}