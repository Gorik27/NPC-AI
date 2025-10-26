using System.Text;
using UnityEngine;

public class WorldDescriptor : MonoBehaviour
{
    public string GenerateWorldContext()
    {
        StringBuilder context = new StringBuilder();
        
        // Time and environment
        context.AppendLine($"Current Time: {GameTimeManager.Instance.GetFormattedTime()}");
        context.AppendLine($"Current Weather: {WeatherSystem.Instance.GetCurrentWeather()}");
        
        // Player context
        context.AppendLine($"Player Location: {PlayerController.Instance.transform.position}");
        context.AppendLine($"Player State: {PlayerController.Instance.GetCurrentState()}");
        
        // Nearby NPCs and their states
        context.AppendLine("Nearby NPCs:");
        foreach (var npc in NPCManager.Instance.GetNPCsInRadius(PlayerController.Instance.transform.position, 20f))
        {
            context.AppendLine($"- {npc.displayName}: {npc.stateMachine.CurrentState} at {npc.transform.position}");
        }
        
        return context.ToString();
    }
}

public class NPCAgentDescriptor : MonoBehaviour
{
    private NPCBrain npcBrain;

    private void Awake()
    {
        npcBrain = GetComponent<NPCBrain>();
    }

    public string GenerateNPCContext()
    {
        StringBuilder context = new StringBuilder();
        
        context.AppendLine($"NPC: {npcBrain.displayName}");
        context.AppendLine($"Current State: {npcBrain.stateMachine.CurrentState}");
        context.AppendLine($"Location: {transform.position}");
        context.AppendLine($"Current Activity: {GetCurrentActivity()}");
        context.AppendLine($"Needs: {GetNeedsStatus()}");
        context.AppendLine($"Relationships: {GetRelationshipStatus()}");
        context.AppendLine($"Recent Conversations: {GetConversationHistory()}");
        
        return context.ToString();
    }

    private string GetCurrentActivity()
    {
        // Return current routine activity or behavior
        return "Unknown";
    }

    private string GetNeedsStatus()
    {
        // Return needs status from NeedSystem
        return "All needs satisfied";
    }

    private string GetRelationshipStatus()
    {
        // Return relationship summary
        return "Good relationships with nearby NPCs";
    }

    private string GetConversationHistory()
    {
        // Return recent conversation highlights
        return "No recent conversations";
    }
}