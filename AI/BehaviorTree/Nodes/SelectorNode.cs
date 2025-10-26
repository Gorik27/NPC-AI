using System.Collections.Generic;
using UnityEngine;

public class SelectorNode : BaseNode
{
    [SerializeField] private List<BaseNode> children = new List<BaseNode>();
    
    private int currentChildIndex = 0;

    public override NodeStatus Evaluate()
    {
        if (!started)
        {
            started = true;
            currentChildIndex = 0;
        }

        while (currentChildIndex < children.Count)
        {
            BaseNode child = children[currentChildIndex];
            NodeStatus childStatus = child.Evaluate();

            if (childStatus == NodeStatus.Running)
            {
                status = NodeStatus.Running;
                return status;
            }
            else if (childStatus == NodeStatus.Success)
            {
                ResetNode();
                status = NodeStatus.Success;
                return status;
            }

            currentChildIndex++;
        }

        ResetNode();
        status = NodeStatus.Failure;
        return status;
    }

    public override void ResetNode()
    {
        base.ResetNode();
        currentChildIndex = 0;
        foreach (var child in children)
        {
            if (child != null)
                child.ResetNode();
        }
    }

    public void AddChild(BaseNode child)
    {
        if (child != null && !children.Contains(child))
        {
            children.Add(child);
        }
    }

    public void RemoveChild(BaseNode child)
    {
        children.Remove(child);
    }
}