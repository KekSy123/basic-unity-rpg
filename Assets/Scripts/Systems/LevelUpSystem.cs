using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpSystem : MonoBehaviour
{
    public int currentLevel;
    public int baseXP = 20;
    public int currentXP;

    public int xpForNextLevel;
    public int xpDifferenceToNextLevel;
    public int totalXpDifference;

    public float fillAmount;
    public float reverseFillAmount;

    public int statPoints;
    public int skillPoints;

    [Header("Level Up UI")]
    public Text PlayerLevelStatus;
    public GameObject LevelUpCanvas;
    public Slider LevelUpBar;
   
    // Start is called before the first frame update
    void Update()
    {
        // InvokeRepeating("AddXP", 1f, 1f);
        PlayerLevelStatus.text = currentLevel.ToString();
        LevelUpBar.maxValue = xpForNextLevel;
        LevelUpBar.value = currentXP;
    }

     public void AddXP ()
     {
        CalculateLevel(5);
     }

    void  CalculateLevel(int amount)
    {
        currentXP += amount;

        int temp_cur_level = (int)Mathf.Sqrt(currentXP / baseXP)+1;

        if (currentLevel != temp_cur_level)
        {
            currentLevel = temp_cur_level;
        }

        //Vice versa
        xpForNextLevel = baseXP * currentLevel  * currentLevel;
        xpDifferenceToNextLevel = xpForNextLevel - currentXP;
        totalXpDifference = xpForNextLevel - (baseXP * (currentLevel-1) * (currentLevel-1));

        fillAmount = (float)xpDifferenceToNextLevel / (float)totalXpDifference;
        reverseFillAmount = 1 - fillAmount;

        statPoints = 5 * (currentLevel-1);
        skillPoints = 15 * (currentLevel-1);

    }

}
