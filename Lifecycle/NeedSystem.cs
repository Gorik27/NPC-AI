using System;
using UnityEngine;

[System.Serializable]
public class Need
{
    public string needName;
    public float currentValue = 100f;
    public float maxValue = 100f;
    public float decayRate = 1f; // per minute
    public float lowThreshold = 30f;
    public bool isCritical = false;

    public event Action<Need> OnNeedCritical;
    public event Action<Need> OnNeedSatisfied;

    public void Update(float deltaTime)
    {
        float previousValue = currentValue;
        currentValue -= decayRate * (deltaTime / 60f); // Convert to per-minute rate
        currentValue = Mathf.Clamp(currentValue, 0f, maxValue);

        // Check for state changes
        if (!isCritical && currentValue <= lowThreshold)
        {
            isCritical = true;
            OnNeedCritical?.Invoke(this);
        }
        else if (isCritical && currentValue > lowThreshold)
        {
            isCritical = false;
            OnNeedSatisfied?.Invoke(this);
        }
    }

    public void Satisfy(float amount)
    {
        currentValue += amount;
        currentValue = Mathf.Clamp(currentValue, 0f, maxValue);
    }
}

public class NeedSystem : MonoBehaviour
{
    [Header("NPC Needs")]
    public Need hunger = new Need { needName = "Hunger" };
    public Need energy = new Need { needName = "Energy" };
    public Need social = new Need { needName = "Social" };
    public Need hygiene = new Need { needName = "Hygiene" };

    private NPCBrain npcBrain;

    private void Awake()
    {
        npcBrain = GetComponent<NPCBrain>();

        // Subscribe to need events
        hunger.OnNeedCritical += OnNeedCritical;
        energy.OnNeedCritical += OnNeedCritical;
        social.OnNeedCritical += OnNeedCritical;
        hygiene.OnNeedCritical += OnNeedCritical;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        // Update all needs
        hunger.Update(deltaTime);
        energy.Update(deltaTime);
        social.Update(deltaTime);
        hygiene.Update(deltaTime);
    }

    private void OnNeedCritical(Need criticalNeed)
    {
        // Notify the NPC brain about critical need
        Debug.Log($"{npcBrain.npcId} has critical need: {criticalNeed.needName}");

        // Trigger event for behavior tree or other systems
        EventSystem.Instance.TriggerEvent($"NPC_{npcBrain.npcId}_NeedCritical", 
            new { need = criticalNeed.needName, value = criticalNeed.currentValue });
    }

    public Need GetMostCriticalNeed()
    {
        Need mostCritical = null;
        float lowestValue = float.MaxValue;

        CheckNeed(hunger, ref mostCritical, ref lowestValue);
        CheckNeed(energy, ref mostCritical, ref lowestValue);
        CheckNeed(social, ref mostCritical, ref lowestValue);
        CheckNeed(hygiene, ref mostCritical, ref lowestValue);

        return mostCritical;
    }

    private void CheckNeed(Need need, ref Need mostCritical, ref float lowestValue)
    {
        if (need.currentValue < lowestValue)
        {
            mostCritical = need;
            lowestValue = need.currentValue;
        }
    }

    public bool HasCriticalNeed()
    {
        return hunger.isCritical || energy.isCritical || social.isCritical || hygiene.isCritical;
    }
}