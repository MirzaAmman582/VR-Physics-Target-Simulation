using UnityEngine;
using System.Collections.Generic;

public class DifficultyManager : MonoBehaviour
{
    private bool isHardMode = false;
    private Dictionary<GameObject, Vector3> originalPositions = new Dictionary<GameObject, Vector3>();

    public void ToggleDifficulty()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Target");

        Debug.Log($"🔍 [DEBUG] Found {targets.Length} targets in the scene.");

        if (targets.Length == 0)
        {
            Debug.LogError("❌ ERROR: No objects with the 'Target' tag were found! Check that all targets have the correct tag.");
            return;
        }

        foreach (GameObject target in targets)
        {
            if (!originalPositions.ContainsKey(target))
            {
                originalPositions[target] = target.transform.position; 
            }

            if (isHardMode) 
            {
                MoveUpDown moveScript = target.GetComponent<MoveUpDown>();
                if (moveScript != null)
                {
                    Destroy(moveScript);
                    Debug.Log($"🛑 Removed MoveUpDown from {target.name}");
                }

                target.transform.position = originalPositions[target]; 
                Debug.Log($"🔄 Reset {target.name} to original position {originalPositions[target]}");
            }
            else 
            {
                if (!target.GetComponent<MoveUpDown>())
                {
                    target.AddComponent<MoveUpDown>();
                    Debug.Log($"🚀 Added MoveUpDown to {target.name}");
                }
            }
        }

        isHardMode = !isHardMode;
        Debug.Log($"🎯 Difficulty Toggled: Hard Mode is now {isHardMode}");
    }

    
    public bool IsHardMode()
    {
        return isHardMode;
    }
}

