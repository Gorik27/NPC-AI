using UnityEngine;

public class TestScenario : Scenario
{
    private void Start()
    {
        scenarioId = "test_scenario";
        description = "Test scenario with two NPCs meeting";
        
        participatingNPCs.Add("villager_01");
        participatingNPCs.Add("villager_02");
        
        // Create actions
        var moveAction1 = gameObject.AddComponent<MoveToAction>();
        moveAction1.actionName = "Move NPC1 to center";
        moveAction1.npcId = "villager_01";
        moveAction1.targetPosition = new Vector3(0, 0, 2);
        
        var moveAction2 = gameObject.AddComponent<MoveToAction>();
        moveAction2.actionName = "Move NPC2 to center";
        moveAction2.npcId = "villager_02";
        moveAction2.targetPosition = new Vector3(2, 0, 0);
        
        var waitAction = gameObject.AddComponent<WaitAction>();
        waitAction.actionName = "Wait at meeting point";
        waitAction.waitDuration = 5f;
        
        actions.Add(moveAction1);
        actions.Add(moveAction2);
        actions.Add(waitAction);
    }
}