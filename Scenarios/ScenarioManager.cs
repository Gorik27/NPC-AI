using System.Collections.Generic;
using UnityEngine;

public class ScenarioManager : MonoBehaviour
{
    public static ScenarioManager Instance { get; private set; }
    
    private Dictionary<string, Scenario> activeScenarios = new Dictionary<string, Scenario>();
    private Queue<Scenario> scenarioQueue = new Queue<Scenario>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ExecuteScenario(Scenario scenario)
    {
        if (scenario.CanExecute())
        {
            activeScenarios[scenario.scenarioId] = scenario;
            scenario.OnScenarioCompleted += OnScenarioCompleted;
            scenario.Execute();
        }
    }

    public void QueueScenario(Scenario scenario)
    {
        scenarioQueue.Enqueue(scenario);
        ProcessQueue();
    }

    private void ProcessQueue()
    {
        if (scenarioQueue.Count > 0 && activeScenarios.Count == 0)
        {
            ExecuteScenario(scenarioQueue.Dequeue());
        }
    }

    private void OnScenarioCompleted(Scenario scenario)
    {
        activeScenarios.Remove(scenario.scenarioId);
        scenario.OnScenarioCompleted -= OnScenarioCompleted;
        ProcessQueue();
    }
}