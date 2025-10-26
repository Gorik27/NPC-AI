using System;
using UnityEngine;

public abstract class ScenarioAction : MonoBehaviour
{
    public string actionName;
    public string[] requiredParticipants;
    public float timeout = 30f; // seconds

    protected Scenario scenario;
    protected Action<bool> onCompleted;
    protected float startTime;

    public virtual void Initialize(Scenario scenario)
    {
        this.scenario = scenario;
    }

    public virtual void Execute(Action<bool> onCompleted)
    {
        this.onCompleted = onCompleted;
        startTime = Time.time;

        Debug.Log($"Executing scenario action: {actionName}");
    }

    public virtual void Update()
    {
        // Check for timeout
        if (Time.time - startTime > timeout)
        {
            Debug.LogWarning($"Scenario action {actionName} timed out");
            onCompleted?.Invoke(false);
        }
    }

    public virtual void Cancel()
    {
        Debug.Log($"Canceling scenario action: {actionName}");
        onCompleted?.Invoke(false);
    }

    protected virtual void Complete(bool success)
    {
        onCompleted?.Invoke(success);
    }
}

// Example concrete action implementations:

public class MoveToAction : ScenarioAction
{
    public string npcId;
    public Vector3 targetPosition;
    public float stoppingDistance = 1f;

    private NPCBrain npc;

    public override void Execute(Action<bool> onCompleted)
    {
        base.Execute(onCompleted);

        npc = NPCManager.Instance.GetNPC(npcId);
        if (npc != null)
        {
            npc.MoveToLocation(targetPosition, OnArrival);
        }
        else
        {
            Complete(false);
        }
    }

    private void OnArrival()
    {
        Complete(true);
    }
}

// Renamed from DialogueAction to ScenarioDialogueAction to avoid conflict
public class ScenarioDialogueAction : ScenarioAction
{
    public string npcId;
    public string dialogueTreeId;
    public string targetNpcId; // for NPC-to-NPC dialogue

    private NPCBrain speaker;
    private NPCBrain listener;

    public override void Execute(Action<bool> onCompleted)
    {
        base.Execute(onCompleted);

        speaker = NPCManager.Instance.GetNPC(npcId);
        listener = targetNpcId != null ? NPCManager.Instance.GetNPC(targetNpcId) : null;

        if (speaker != null)
        {
            bool started = DialogueManager.Instance.StartDialogue(dialogueTreeId, speaker, listener);
            if (started)
            {
                // Subscribe to dialogue completion event
                // You'll need to implement this in your DialogueManager
                EventSystem.Instance.Subscribe($"Dialogue_Complete_{dialogueTreeId}", OnDialogueComplete);
            }
            else
            {
                Complete(false);
            }
        }
        else
        {
            Complete(false);
        }
    }

    private void OnDialogueComplete(object data)
    {
        EventSystem.Instance.Unsubscribe($"Dialogue_Complete_{dialogueTreeId}", OnDialogueComplete);
        Complete(true);
    }
}

public class WaitAction : ScenarioAction
{
    public float waitDuration = 5f;

    private float endTime;

    public override void Execute(Action<bool> onCompleted)
    {
        base.Execute(onCompleted);
        endTime = Time.time + waitDuration;
    }

    public override void Update()
    {
        base.Update();

        if (Time.time >= endTime)
        {
            Complete(true);
        }
    }
}

public class AnimationAction : ScenarioAction
{
    public string npcId;
    public string animationTrigger;
    public float animationDuration = 3f;

    private NPCBrain npc;
    private float endTime;

    public override void Execute(Action<bool> onCompleted)
    {
        base.Execute(onCompleted);

        npc = NPCManager.Instance.GetNPC(npcId);
        if (npc != null)
        {
            // Trigger animation - you'll need to hook this up to your animation system
            Animator animator = npc.GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetTrigger(animationTrigger);
            }

            endTime = Time.time + animationDuration;
        }
        else
        {
            Complete(false);
        }
    }

    public override void Update()
    {
        base.Update();

        if (Time.time >= endTime)
        {
            Complete(true);
        }
    }
}