using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPCBrain : MonoBehaviour
{
    [Header("NPC Configuration")]
    public string npcId;
    public string displayName;
    
    [Header("Components")]
    public AIStateMachine stateMachine;
    public NavMeshAgent navMeshAgent;
    public BehaviorTree behaviorTree;
    public DailyRoutine dailyRoutine;
    public NeedSystem needSystem;

    private void Awake()
    {
        // Get required components
        stateMachine = GetComponent<AIStateMachine>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        behaviorTree = GetComponent<BehaviorTree>();
        dailyRoutine = GetComponent<DailyRoutine>();
        needSystem = GetComponent<NeedSystem>();

        // Initialize if not set
        if (string.IsNullOrEmpty(npcId))
            npcId = gameObject.name;
    }

    private void Start()
    {
        InitializeNPC();
    }

    private void InitializeNPC()
    {
        // Register with manager
        if (NPCManager.Instance != null)
            NPCManager.Instance.RegisterNPC(this);
        
        // Start behavior tree if exists
        if (behaviorTree != null)
            behaviorTree.StartTree();
        
        // Start daily routine if exists
        if (dailyRoutine != null)
            dailyRoutine.StartRoutine();
    }

    public void InterruptForScenario(Scenario scenario)
    {
        if (stateMachine != null)
            stateMachine.ChangeState(AIState.ExecutingScenario);
        // Store current state to return to later
    }

    public void MoveToLocation(Vector3 position, System.Action onArrival = null)
    {
        if (navMeshAgent != null)
        {
            navMeshAgent.SetDestination(position);
            StartCoroutine(WaitForDestination(onArrival));
        }
        else
        {
            onArrival?.Invoke();
        }
    }

    private IEnumerator WaitForDestination(System.Action onArrival)
    {
        while (navMeshAgent.pathPending || navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance)
            yield return null;

        onArrival?.Invoke();
    }
}