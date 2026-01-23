using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class Quest 
{
   public enum QuestProgress
   {
        NOT_AVAIBLE,
        AVAILABLE,
        ACCEPTED,
        COMPLETE,
        DONE
  }

    public string title;                    //title for quest
    public int id;                          //ID of the quest
    public QuestProgress progress;          //state of the current quest (enum)
    public string description;              //String from quest reciver
    public string hint;                     //String from quest reciver
    public string congratulation;           //String from quest reciver//
    public string summary;                  //String from quest reciver
    public int nextQuest;                   //the next quest if there is any (chain quest)

    public string questObjective;           //name of the quest objective (use for remove items)
    public int questObjectiveCount;         //number of active quest objectives
    public int questObjectiveRequirement;   //reqiered amount of quest objectives

    //public int xpReward;
    //public int goldReward;
    //public string droppedItem;
}

