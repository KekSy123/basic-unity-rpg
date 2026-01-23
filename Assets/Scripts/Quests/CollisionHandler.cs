using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    public string sceneToLoad;
    public string spawnToPoint;

    private void OnTriggerEnter(Collider other)
    {
        QuestManager.questManager.AddQuestItem("Leave town 1 ", 1);
    }
}
