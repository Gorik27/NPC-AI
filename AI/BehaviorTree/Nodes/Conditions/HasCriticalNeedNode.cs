using UnityEngine;

public class HasCriticalNeedNode : BaseNode
{
    public override NodeStatus Evaluate()
    {
        NeedSystem needSystem = GetComponent<NeedSystem>();
        
        if (needSystem == null)
        {
            status = NodeStatus.Failure;
            return status;
        }

        if (needSystem.HasCriticalNeed())
        {
            status = NodeStatus.Success;
            return status;
        }

        status = NodeStatus.Failure;
        return status;
    }
}