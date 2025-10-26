using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    public GameObject npcPrefab;
    public int numberOfNPCs = 3;
    public float spawnRadius = 10f;

    private void Start()
    {
        SpawnNPCs();
    }

    private void SpawnNPCs()
    {
        for (int i = 0; i < numberOfNPCs; i++)
        {
            Vector3 spawnPosition = transform.position + Random.insideUnitSphere * spawnRadius;
            spawnPosition.y = 1f; // Ensure they spawn above ground

            GameObject npc = Instantiate(npcPrefab, spawnPosition, Quaternion.identity);
            NPCBrain brain = npc.GetComponent<NPCBrain>();
            
            // Set unique NPC data
            brain.npcId = $"villager_{i+1:00}";
            brain.displayName = $"Villager {i+1}";
            
            // Set different routines for each NPC
            DailyRoutine routine = npc.GetComponent<DailyRoutine>();
            if (routine != null)
            {
                SetupNPCRoutine(routine, i);
            }

            npc.name = brain.npcId;
        }
    }

    private void SetupNPCRoutine(DailyRoutine routine, int index)
    {
        // Create different routines based on index
        switch (index)
        {
            case 0: // First NPC - Early riser
                GameObject sphere1 = GameObject.CreatePrimitive(PrimitiveType.Sphere); 
                sphere1.transform.position = new Vector3(5, 0, 5);
                GameObject sphere2 = GameObject.CreatePrimitive(PrimitiveType.Sphere); 
                sphere2.transform.position = new Vector3(0, 0, 0);
                routine.dailyRoutine = new RoutineEntry[] {
                    new RoutineEntry { 
                        activityName = "Work", 
                        startHour = 6, startMinute = 0, durationMinutes = 180,
                        location = sphere1
                    },
                    new RoutineEntry { 
                        activityName = "Break", 
                        startHour = 12, startMinute = 0, durationMinutes = 60,
                        location = sphere2
                    }
                };
                break;
            case 1: // Second NPC - Late worker
                GameObject sphere3 = GameObject.CreatePrimitive(PrimitiveType.Sphere); 
                sphere3.transform.position = new Vector3(-5, 0, 5);
                routine.dailyRoutine = new RoutineEntry[] {
                    new RoutineEntry { 
                        activityName = "Work", 
                        startHour = 10, startMinute = 0, durationMinutes = 240,
                        location = sphere3
                    }
                };
                break;
            case 2: // Third NPC - Multiple activities
                GameObject sphere4 = GameObject.CreatePrimitive(PrimitiveType.Sphere); 
                sphere4.transform.position = new Vector3(3, 0, -3);
                GameObject sphere5 = GameObject.CreatePrimitive(PrimitiveType.Sphere); 
                sphere5.transform.position = new Vector3(-3, 0, -3);            
                routine.dailyRoutine = new RoutineEntry[] {
                    new RoutineEntry { 
                        activityName = "Morning", 
                        startHour = 9, startMinute = 0, durationMinutes = 60,
                        location = sphere4
                    },
                    new RoutineEntry { 
                        activityName = "Work", 
                        startHour = 11, startMinute = 0, durationMinutes = 120,
                        location = sphere5
                    }
                };
                break;
        }
    }
}