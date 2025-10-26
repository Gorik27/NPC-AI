using UnityEngine;

public class WaitNode : BaseNode
{
    [SerializeField] private float waitDuration = 2f;
    
    private float startTime;
    private float elapsedTime;

    public override NodeStatus Evaluate()
    {
        if (!started)
        {
            started = true;
            startTime = Time.time;
            status = NodeStatus.Running;
            Debug.Log($"{gameObject.name} waiting for {waitDuration} seconds");
        }

        elapsedTime = Time.time - startTime;
        
        if (elapsedTime >= waitDuration)
        {
            status = NodeStatus.Success;
            Debug.Log($"{gameObject.name} finished waiting");
            return status;
        }

        status = NodeStatus.Running;
        return status;
    }

    public override void ResetNode()
    {
        base.ResetNode();
        elapsedTime = 0f;
    }

    public void SetWaitDuration(float duration)
    {
        waitDuration = duration;
    }
}