using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager instance {get; private set;}

    public List<Upgrade> upgradeList;
    private Upgrade upgrade1, upgrade2;

    public GameObject upgradePanel, title1, description1, title2, description2;

    public void NewUpgrades()
    {
        
        upgrade1 = upgradeList[Random.Range(0, upgradeList.Count)];
        // Set GUI to show info
        title1.GetComponent<TMP_Text>().SetText(upgrade1.upgradeName);
        description1.GetComponent<TMP_Text>().SetText(upgrade1.upgradeDescription);

        upgrade2 = upgradeList[Random.Range(0, upgradeList.Count)];
        while(true)
        { // Loop through until both upgrades are different
            if(upgrade2 == upgrade1) 
            {
                upgrade2 = upgradeList[Random.Range(0, upgradeList.Count)];
            }else
            {
                break;
            }
        }
        // Set GUI to show info
        title2.GetComponent<TMP_Text>().SetText(upgrade2.upgradeName);
        description2.GetComponent<TMP_Text>().SetText(upgrade2.upgradeDescription);

        upgradePanel.SetActive(true);
        Time.timeScale = 0f; // Pause
    }
    public void SelectUpgrade(bool isUpgrade2)
    {
        if(!isUpgrade2)
        {
            PlayerLogic.logicInstance.AddUpgrade(upgrade1);
        }else
        {
            PlayerLogic.logicInstance.AddUpgrade(upgrade2);
        }

        upgradePanel.SetActive(false);
        Time.timeScale = 1f; // Unpause
    }

    void Awake()
    {
        if(instance == null) instance = this;
    }
}
