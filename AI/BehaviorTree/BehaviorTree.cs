using System.Collections;
using UnityEngine;

public class BehaviorTree : MonoBehaviour
{
    [SerializeField] private BaseNode rootNode;
    [SerializeField] private float tickRate = 0.1f;
    
    private NPCBrain npcBrain;
    private Coroutine treeCoroutine;
    private bool isRunning = false;

    private void Awake()
    {
        npcBrain = GetComponent<NPCBrain>();
    }

    private void Start()
    {
        StartTree();
    }

    public void StartTree()
    {
        if (isRunning) return;
        
        isRunning = true;
        if (treeCoroutine != null) StopCoroutine(treeCoroutine);
        treeCoroutine = StartCoroutine(RunTree());
    }

    public void StopTree()
    {
        isRunning = false;
        if (treeCoroutine != null)
        {
            StopCoroutine(treeCoroutine);
            treeCoroutine = null;
        }
    }

    private IEnumerator RunTree()
    {
        while (isRunning)
        {
            if (rootNode != null && npcBrain != null)
            {
                NodeStatus status = rootNode.Evaluate();
                
                // If the root node succeeds or fails, we might want to restart or handle it
                if (status == NodeStatus.Success || status == NodeStatus.Failure)
                {
                    rootNode.ResetNode(); // Reset for next execution
                }
            }
            yield return new WaitForSeconds(tickRate);
        }
    }

    public void SetRootNode(BaseNode node)
    {
        rootNode = node;
    }
}