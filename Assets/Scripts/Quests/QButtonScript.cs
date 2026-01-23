using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QButtonScript : MonoBehaviour
{
    public int questID;
    public Text questTitle;

    //private GameObject acceptButton;
    //private GameObject giveUpButton;
    //private GameObject completeButton;

    //private QButtonScript acceptButtonScript;
    //private QButtonScript giveUpButtonScript;
    //private QButtonScript completeButtonScript;

    //private void Start()
    //{
    //    acceptButton = GameObject.Find("Quest Canvas").transform.FindChild("Quest Panel").transform.FindChild("Quest Description").transform.FindChild("Buttons Game Object").transform.FindChild("Accept Button").gameObject;
    //    acceptButtonScript = acceptButton.GetComponent<QButtonScript>();

    //    giveUpButton = GameObject.Find("Quest Canvas").transform.FindChild("Quest Panel").transform.FindChild("Quest Description").transform.FindChild("Buttons Game Object").transform.FindChild("Giveup Button").gameObject;
    //    giveUpButtonScript = giveUpButton.GetComponent<QButtonScript>();

    //    completeButton = GameObject.Find("Quest Canvas").transform.FindChild("Quest Panel").transform.FindChild("Quest Description").transform.FindChild("Buttons Game Object").transform.FindChild("Complete Button").gameObject;
    //    completeButtonScript = completeButton.GetComponent<QButtonScript>();

    //    acceptButton.SetActive(false);
    //    giveUpButton.SetActive(false);
    //    completeButton.SetActive(false);
    //}

    //Show all infos 
    public void ShowAllInfos()
    {
        //Accept button

        if (QuestManager.questManager.RequestAvailableQuest(questID))
        {
             QuestUIManager.uiManager.acceptButton.SetActive(true);
             QuestUIManager.uiManager.acceptButtonScript.questID = questID;
        }
        else
        {
            QuestUIManager.uiManager.acceptButton.SetActive(false);
        }

        //Give up button

        if (QuestManager.questManager.RequestAcceptedQuest(questID))
        {
            QuestUIManager.uiManager.giveUpButton.SetActive(true);
            QuestUIManager.uiManager.giveUpButtonScript.questID = questID;
        }
        else
        {
            QuestUIManager.uiManager.giveUpButton.SetActive(false);
        }
        if (QuestManager.questManager.RequestCompletedQuest(questID))
        {
            QuestUIManager.uiManager.completeButton.SetActive(true);
            QuestUIManager.uiManager.completeButtonScript.questID = questID;
        }
        else
        {
            QuestUIManager.uiManager.completeButton.SetActive(false);
        }

        QuestUIManager.uiManager.ShowSelectedQuest(questID);
    }

    public void AcceptQuest()
    {
        QuestManager.questManager.AcceptQuest(questID);
        QuestUIManager.uiManager.HideQuestPanel();

        //Update all NPCS
        QuestObject[] currentQuestGuys = FindObjectsOfType(typeof(QuestObject)) as QuestObject[];
        foreach(QuestObject obj in currentQuestGuys)
        {
            obj.SetQuestMarker();
        }
    }

    public void GiveUpQuest()
    {
        QuestManager.questManager.GiveUpQuest(questID);
        QuestUIManager.uiManager.HideQuestPanel();

        //Update all NPCS
        QuestObject[] currentQuestGuys = FindObjectsOfType(typeof(QuestObject)) as QuestObject[];
        foreach (QuestObject obj in currentQuestGuys)
        {
            obj.SetQuestMarker();
        }
    }

    public void CompleteQuest()
    {
        QuestManager.questManager.CompleteQuest(questID);
        QuestUIManager.uiManager.HideQuestPanel();

        //Update all NPCS
        QuestObject[] currentQuestGuys = FindObjectsOfType(typeof(QuestObject)) as QuestObject[];
        foreach (QuestObject obj in currentQuestGuys)
        {
            obj.SetQuestMarker();
        }
    }

    public void ClosePanel()
    {
        QuestUIManager.uiManager.HideQuestPanel();

        QuestUIManager.uiManager.acceptButton.SetActive(false);
        QuestUIManager.uiManager.giveUpButton.SetActive(false);
        QuestUIManager.uiManager.completeButton.SetActive(false);
    }
}

