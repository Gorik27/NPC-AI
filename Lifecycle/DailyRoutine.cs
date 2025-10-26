using System;
using System.Collections;
using UnityEngine;

[System.Serializable]
public class RoutineEntry
{
    public string activityName;
    public int startHour;
    public int startMinute;
    public int durationMinutes;
    public GameObject location;
    public string behaviorTreeId;
}

public class DailyRoutine : MonoBehaviour
{
    [SerializeField] public RoutineEntry[] dailyRoutine;
    
    private NPCBrain npcBrain;
    private Coroutine routineCoroutine;
    private int currentRoutineIndex = -1;
    private PatrolBehaviorTree behaviorTree;
    private bool in_b_tree = false; 

    private void Awake()
    {
        npcBrain = GetComponent<NPCBrain>();
    }

    public void StartRoutine()
    {
        if (!this.enabled) return;
        if (routineCoroutine != null) 
        {
            if (in_b_tree)
            {
                behaviorTree.Disable(); 
                in_b_tree = false;
                behaviorTree = null;
                Debug.Log("Disable btree (from stop coroutine)");
                }
            StopCoroutine(routineCoroutine);
        }
        routineCoroutine = StartCoroutine(ExecuteDailyRoutine());
    }

    private IEnumerator ExecuteDailyRoutine()
    {
        while (true)
        {
            int currentTime = GameTimeManager.Instance.GetCurrentHour() * 60 + GameTimeManager.Instance.GetCurrentMinute();
            
            // Find current activity
            int nextActivity = -1;
            for (int i = 0; i < dailyRoutine.Length; i++)
            {
                int activityTime = dailyRoutine[i].startHour * 60 + dailyRoutine[i].startMinute;
                if (currentTime >= activityTime && currentTime < activityTime + dailyRoutine[i].durationMinutes)
                {
                    nextActivity = i;
                    break;
                }
            }
            

            // Execute activity if changed
            if (nextActivity != -1 && nextActivity != currentRoutineIndex)
            {
                currentRoutineIndex = nextActivity;
                Debug.Log($"Current activity (from DailyRutine): {dailyRoutine[currentRoutineIndex].activityName}");
                ExecuteRoutineEntry(dailyRoutine[currentRoutineIndex]);
            }

            yield return new WaitForSeconds(1.0f); // Check every second
        }
    }

    private void ExecuteRoutineEntry(RoutineEntry entry)
    {
        if (!this.enabled) return;
        if(in_b_tree)
            {
                behaviorTree.Disable(); 
                in_b_tree = false;
                behaviorTree = null;
                Debug.Log("Disable btree (from start another routine)");
            }
        npcBrain.MoveToLocation(entry.location.transform.position, () =>
        {
            // Start specific behavior when arrived
            if (!string.IsNullOrEmpty(entry.behaviorTreeId))
            {
                behaviorTree = GetComponent<PatrolBehaviorTree>();
                behaviorTree.Enable();
                in_b_tree = true;
                Debug.Log("Enable btree");
            }
        });
    }
}