using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{

    private int nextSceneToLoad;

    void Start()
    {
        nextSceneToLoad = SceneManager.GetActiveScene().buildIndex + 1;
    }

    private void OnTriggerEnter(Collider other)
    {    
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("Player encountered portal");
            SceneManager.LoadScene(nextSceneToLoad);
            QuestManager.questManager.AddQuestItem("Leave town 1 ", 1);
        }
    }
}
