using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> weaponList;
    private GameObject option1, option2, currentWeapon;
    public GameObject currentWeaponText, title1, description1, selectText1, title2, description2, selectText2;

    private void PickItems()
    {
        option1 = weaponList[Random.Range(0, weaponList.Count)];
        while(true)
        { // Loop through until option is unique
            if(option1 == currentWeapon) 
            {
                option1 = weaponList[Random.Range(0, weaponList.Count)];
            }else
            {
                break;
            }
        }
        // Set GUI to show info
        title1.GetComponent<TMP_Text>().SetText(option1.GetComponent<ProjectileLogic>().weaponName);
        description1.GetComponent<TMP_Text>().SetText(option1.GetComponent<ProjectileLogic>().weaponDescription);
        selectText1.GetComponent<TMP_Text>().SetText("{0}g", option1.GetComponent<ProjectileLogic>().weaponCost);

        
        option2 = weaponList[Random.Range(0, weaponList.Count)];
        while(true)
        { // Loop through until both options are unique
            if(option2 == currentWeapon || option2 == option1) 
            {
                option2 = weaponList[Random.Range(0, weaponList.Count)];
            }else
            {
                break;
            }
        }
        // Set GUI to show info
        title2.GetComponent<TMP_Text>().SetText(option2.GetComponent<ProjectileLogic>().weaponName);
        description2.GetComponent<TMP_Text>().SetText(option2.GetComponent<ProjectileLogic>().weaponDescription);
        selectText2.GetComponent<TMP_Text>().SetText("{0}g", option2.GetComponent<ProjectileLogic>().weaponCost);
    }

    public void BuyItem(int option)
    {
        if(option == 0)
        {
            if(PlayerLogic.logicInstance.currentGold >= option1.GetComponent<ProjectileLogic>().weaponCost)
            {
                PlayerLogic.logicInstance.SetWeapon(option1);
                ManageScenes.instance.loadScene("Gameplay");
            }
        }else if(option == 1)
        {
            if(PlayerLogic.logicInstance.currentGold >= option2.GetComponent<ProjectileLogic>().weaponCost)
            {
                PlayerLogic.logicInstance.SetWeapon(option2);
                ManageScenes.instance.loadScene("Gameplay");
            }
        }else if(option == -1)
        {
            ManageScenes.instance.loadScene("Gameplay");
        }
    }

    private void Start()
    {
        currentWeapon = PlayerLogic.logicInstance.projectile;
        currentWeaponText.GetComponent<TMP_Text>().SetText("Currently: " + currentWeapon.GetComponent<ProjectileLogic>().weaponName);

        PickItems();

    }
}
