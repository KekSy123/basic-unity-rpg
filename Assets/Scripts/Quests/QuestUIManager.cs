using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class QuestUIManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static QuestUIManager uiManager;

    //Bools
    public bool questAvailable = false;
    public bool questRunning = false;
    private bool questPanelActive = false;
    private bool questLogPanelActive = false;

    //Panel
    public GameObject questPanel;
    public GameObject questLogPanel;

    //Quest object 

    private QuestObject CurrentQuestObject;

    //Quest lists.
    public List<Quest> availableQuests = new List<Quest>();
    public List<Quest> activeQuests = new List<Quest>();

    //Buttons
    public GameObject qButton;
    public GameObject qLogButton;
    private List<GameObject> qButtons = new List<GameObject>();

    public GameObject acceptButton;
    public GameObject giveUpButton;
    public GameObject completeButton;

    //Spacer
    public Transform qButtonSpacer1;     //spacer for qButton
    public Transform qButtonSpacer2;     //running qButton
    public Transform qLogButtonSpacer;   //running in qLog

    //Quest Infos
    public Text questTitle;
    public Text questDescription;
    public Text questSummary;

    //Quest Log Infos
    public Text questLogTitle;
    public Text questLogDescription;
    public Text questLogSummary;

    public QButtonScript acceptButtonScript;
    public QButtonScript giveUpButtonScript;
    public QButtonScript completeButtonScript;

    void Start()
    {
        var root = GameObject.Find("Quest Canvas")
            .transform.Find("Quest Panel")
            .transform.Find("Quest Description")
            .transform.Find("Buttons Game Object");

        acceptButton = root.Find("Accept Button").gameObject;
        giveUpButton = root.Find("Giveup Button").gameObject;
        completeButton = root.Find("Complete Button").gameObject;

        acceptButtonScript = acceptButton.GetComponent<QButtonScript>();
        giveUpButtonScript = giveUpButton.GetComponent<QButtonScript>();
        completeButtonScript = completeButton.GetComponent<QButtonScript>();

        HideAllActionButtons();
        HideQuestPanel();
    }


    void Awake()
    {
        if (uiManager == null)
        {
            uiManager = this;
        }
        else if (uiManager != this)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            questLogPanelActive = !questLogPanelActive;
            ShowQuestLogPanel();
        }
    }

    //Called from quest object
    public void CheckQuests(QuestObject questObject)
    {
        CurrentQuestObject = questObject;
        QuestManager.questManager.QuestRequest(questObject);
        if ((questRunning || questAvailable) && !questPanelActive)
        {
            ShowQuestPanel();
        }
        else
        {
            Debug.Log("No quests available");
        }
    }

    //Show panel
    public void ShowQuestPanel()
    {
        questPanelActive = true;
        questPanel.SetActive(questPanelActive);
        //Fill in data
        FillQuestButtons();
        //quest Log
    }

    public void ShowQuestLogPanel()
    {
        questLogPanel.SetActive(questLogPanelActive);
        if(questLogPanelActive && !questPanelActive)
        {
            foreach(Quest curQuest in QuestManager.questManager.currentQuestList)
            {
                GameObject questButton = Instantiate(qLogButton);
                QLogButtonScript qbutton = questButton.GetComponent<QLogButtonScript>();

                qbutton.questID = curQuest.id;
                qbutton.questTitle.text = curQuest.title;

                questButton.transform.SetParent(qLogButtonSpacer, false);
                qButtons.Add(questButton);
            }
        }
        else if (!questLogPanelActive && !questPanelActive)
        {
            HideQuestLogPanel();
        }
    }
    //Show panel
    public void ShowQuestLog(Quest activeQuest)
    {
        questLogTitle.text = activeQuest.title;
        if(activeQuest.progress == Quest.QuestProgress.ACCEPTED)
        {
            questLogDescription.text = activeQuest.hint;
            questLogSummary.text = activeQuest.questObjective + " : " + activeQuest.questObjectiveCount + " / " + activeQuest.questObjectiveRequirement;
        }
        else if(activeQuest.progress == Quest.QuestProgress.COMPLETE)
        {
            questLogDescription.text = activeQuest.congratulation;
            questLogSummary.text = activeQuest.questObjective + " : " + activeQuest.questObjectiveCount + " / " + activeQuest.questObjectiveRequirement;
        }
    }
    //quest Log

    // hide quest panel 
    public void HideQuestPanel()
    {
        questPanelActive = false;

        questTitle.text = "";
        questDescription.text = "";
        questSummary.text = "";

        HideAllActionButtons();
        ClearQuestButtons();

        questPanel.SetActive(false);
    }

    void ClearQuestButtons()
    {
        foreach (var btn in qButtons)
            Destroy(btn);
        qButtons.Clear();
    }

    
    //Hide quest log panel
    public void HideQuestLogPanel()
    {
        questLogPanelActive = false;

        questLogTitle.text = "";
        questLogDescription.text = "";
        questLogSummary.text = "";

        // clear button list
        for(int i = 0; i < qButtons.Count; i++)
        {
            Destroy(qButtons[i]);
        }
        qButtons.Clear();
        questLogPanel.SetActive(questLogPanelActive);
    }

    void HideAllActionButtons()
    {
        acceptButton.SetActive(false);
        giveUpButton.SetActive(false);
        completeButton.SetActive(false);
    }

    //Fill buttons for quest panel
    void FillQuestButtons()
    {
        foreach (Quest availableQuest in availableQuests)
        {
            GameObject questButton = Instantiate(qButton);
            QButtonScript qBScript = questButton.GetComponent<QButtonScript>();

            qBScript.questID = availableQuest.id;
            qBScript.questTitle.text = availableQuest.title;

            questButton.transform.SetParent(qButtonSpacer1, false);
            qButtons.Add(questButton);
        }
        foreach (Quest activeQuest in activeQuests)
        {
            GameObject questButton = Instantiate(qButton);
            QButtonScript qBScript = questButton.GetComponent<QButtonScript>();

            qBScript.questID = activeQuest.id;
            qBScript.questTitle.text = activeQuest.title;

            questButton.transform.SetParent(qButtonSpacer2, false);
            qButtons.Add(questButton);
        }
    }

    //Show quest on button press in quest
    public void ShowSelectedQuest(int questID)
    {
        HideAllActionButtons();

        Quest quest = null;

        quest = availableQuests.Find(q => q.id == questID);
        if (quest != null)
        {
            questTitle.text = quest.title;
            questDescription.text = quest.description;
            questSummary.text =
                $"{quest.questObjective} : {quest.questObjectiveCount} / {quest.questObjectiveRequirement}";

            acceptButton.SetActive(true);
            acceptButtonScript.questID = questID;
            return;
        }

        quest = activeQuests.Find(q => q.id == questID);
        if (quest != null)
        {
            questTitle.text = quest.title;

            if (quest.progress == Quest.QuestProgress.ACCEPTED)
            {
                questDescription.text = quest.hint;
                questSummary.text =
                    $"{quest.questObjective} : {quest.questObjectiveCount} / {quest.questObjectiveRequirement}";


                giveUpButton.SetActive(true);
                giveUpButtonScript.questID = questID;
            }
            else if (quest.progress == Quest.QuestProgress.COMPLETE)
            {
                questDescription.text = quest.congratulation;
                questSummary.text =
                    $"{quest.questObjective} : {quest.questObjectiveCount} / {quest.questObjectiveRequirement}";

                completeButton.SetActive(true);
                completeButtonScript.questID = questID;
            }
        }
    }
}
