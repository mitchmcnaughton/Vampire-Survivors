using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelUpMenu : MonoBehaviour
{

    [Header("Level Up Menu")]
    public GameObject levelUpMenu;

    public bool isLevelUp = false;
    private TMP_Text upgrade1StatBefore;
    private TMP_Text upgrade1StatAfter;
    private TMP_Text upgrade2StatBefore;
    private TMP_Text upgrade2StatAfter;
    private TMP_Text upgrade3StatBefore;
    private TMP_Text upgrade3StatAfter;

    private string choiceOne;
    private string choiceTwo;
    private string choiceThree;

    [Header("Player stats")]
    public PlayerMovement playerMovement; //for moveSpeed and roll speed
    public SingleMeleeAutoAttack singleMeleeAutoAttack; //for damage + attack cooldown (cooldown) + ultimateCooldown




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        levelUpMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }




    public void StartLevelMenu()
    {
        isLevelUp = true;

        levelUpMenu.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("LevelUpMenu: Game Paused");
    }

    public void ResumeLevelMenu()
    {
        isLevelUp = false;

        levelUpMenu.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("LevelUpMenu: Game Resumed");
    }


    //the reasoning for the "after" sections being before the "before" sections is because i had to change the after part initially so this was easier
    public void UpgradeOneChoice(string choiceOne)
    {
        GameObject upgradeStat1After = GameObject.Find("Upgrade1StatAfter");
        upgrade1StatAfter = upgradeStat1After.GetComponentInChildren<TMP_Text>();

        GameObject upgradeStat1Before = GameObject.Find("Upgrade1StatBefore");
        upgrade1StatBefore = upgradeStat1Before.GetComponentInChildren<TMP_Text>();

        if (choiceOne == "Attack Damage")
        {
            upgrade1StatAfter.text = (singleMeleeAutoAttack.damage + 1).ToString();
            upgrade1StatBefore.text = singleMeleeAutoAttack.damage.ToString();

        }
        else if (choiceOne == "Attack Speed")
        {
            upgrade1StatAfter.text = (singleMeleeAutoAttack.cooldown * 0.9).ToString();
            upgrade1StatBefore.text = singleMeleeAutoAttack.cooldown.ToString();
        }
        else if (choiceOne == "Move Speed")
        {
            upgrade1StatAfter.text = (playerMovement.moveSpeed * 1.1).ToString();
            upgrade1StatBefore.text = playerMovement.moveSpeed.ToString();
        }
        else if (choiceOne == "Ultimate Cooldown")
        {
            upgrade1StatAfter.text = (singleMeleeAutoAttack.ultimateCooldown * 0.9).ToString();
            upgrade1StatBefore.text = singleMeleeAutoAttack.ultimateCooldown.ToString();

        }
        else if (choiceOne == "Roll Distance")
        {
            upgrade1StatAfter.text = (playerMovement.rollSpeed * 1.15).ToString();
            upgrade1StatBefore.text = playerMovement.rollSpeed.ToString();
        }

    }

    public void UpgradeTwoChoice(string choiceTwo)
    {
        GameObject upgradeStat2After = GameObject.Find("Upgrade2StatAfter");
        upgrade2StatAfter = upgradeStat2After.GetComponentInChildren<TMP_Text>();

        GameObject upgradeStat2Before = GameObject.Find("Upgrade2StatBefore");
        upgrade2StatBefore = upgradeStat2Before.GetComponentInChildren<TMP_Text>();

        if (choiceTwo == "Attack Damage")
        {
            upgrade2StatAfter.text = (singleMeleeAutoAttack.damage + 1).ToString();
            upgrade2StatBefore.text = singleMeleeAutoAttack.damage.ToString();

        }
        else if (choiceTwo == "Attack Speed")
        {
            upgrade2StatAfter.text = (singleMeleeAutoAttack.cooldown * 0.9).ToString();
            upgrade2StatBefore.text = singleMeleeAutoAttack.cooldown.ToString();
        }
        else if (choiceTwo == "Move Speed")
        {
            upgrade2StatAfter.text = (playerMovement.moveSpeed * 1.1).ToString();
            upgrade2StatBefore.text = playerMovement.moveSpeed.ToString();
        }
        else if (choiceTwo == "Ultimate Cooldown")
        {
            upgrade2StatAfter.text = (singleMeleeAutoAttack.ultimateCooldown * 0.9).ToString();
            upgrade2StatBefore.text = singleMeleeAutoAttack.ultimateCooldown.ToString();

        }
        else if (choiceTwo == "Roll Distance")
        {
            upgrade2StatAfter.text = (playerMovement.rollSpeed * 1.15).ToString();
            upgrade2StatBefore.text = playerMovement.rollSpeed.ToString();
        }

    }


    public void UpgradeThreeChoice(string choiceThree)
    {
        GameObject upgradeStat3After = GameObject.Find("Upgrade3StatAfter");
        upgrade3StatAfter = upgradeStat3After.GetComponentInChildren<TMP_Text>();

        GameObject upgradeStat3Before = GameObject.Find("Upgrade3StatBefore");
        upgrade3StatBefore = upgradeStat3Before.GetComponentInChildren<TMP_Text>();

        if (choiceThree == "Attack Damage")
        {
            upgrade3StatAfter.text = (singleMeleeAutoAttack.damage + 1).ToString();
            upgrade3StatBefore.text = singleMeleeAutoAttack.damage.ToString();

        }
        else if (choiceThree == "Attack Speed")
        {
            upgrade3StatAfter.text = (singleMeleeAutoAttack.cooldown * 0.9).ToString();
            upgrade3StatBefore.text = singleMeleeAutoAttack.cooldown.ToString();
        }
        else if (choiceThree == "Move Speed")
        {
            upgrade3StatAfter.text = (playerMovement.moveSpeed * 1.1).ToString();
            upgrade3StatBefore.text = playerMovement.moveSpeed.ToString();
        }
        else if (choiceThree == "Ultimate Cooldown")
        {
            upgrade3StatAfter.text = (singleMeleeAutoAttack.ultimateCooldown * 0.9).ToString();
            upgrade3StatBefore.text = singleMeleeAutoAttack.ultimateCooldown.ToString();

        }
        else if (choiceThree == "Roll Distance")
        {
            upgrade3StatAfter.text = (playerMovement.rollSpeed * 1.15).ToString();
            upgrade3StatBefore.text = playerMovement.rollSpeed.ToString();
        }

    }

    public void UpgradeChoices()

    {
        //makes two lists one for the words
        List<string> upgradeChoices = new List<string> { "Attack Damage", "Attack Speed", "Move Speed", "Ultimate Cooldown", "Roll Distance" };

        List<Sprite> upgradeIcons;

        //makes a list for the pictures associated with the stats(in order)
        Sprite[] loadedSprites = Resources.LoadAll<Sprite>("Upgrade Icons");
        upgradeIcons = new List<Sprite>(loadedSprites);

        //randomly chooses 3 choices from the list and removes them so they cant be picked again
        int choiceOneNo = Random.Range(0, 5);

        choiceOne = upgradeChoices[choiceOneNo];

        UpgradeOneChoice(choiceOne);

        Sprite iconOne = upgradeIcons[choiceOneNo];

        upgradeChoices.Remove(choiceOne);

        upgradeIcons.RemoveAt(choiceOneNo);


        int choiceTwoNo = Random.Range(0, 4);

        choiceTwo = upgradeChoices[choiceTwoNo];

        UpgradeTwoChoice(choiceTwo);

        Sprite iconTwo = upgradeIcons[choiceTwoNo];

        upgradeIcons.RemoveAt(choiceTwoNo);

        upgradeChoices.Remove(choiceTwo);


        int choiceThreeNo = Random.Range(0, 3);

        choiceThree = upgradeChoices[choiceThreeNo];

        UpgradeThreeChoice(choiceThree);


        //finds the uprgade 1 img in the scene and changes it to the first option

        GameObject imageObjOne = GameObject.Find("Upgrade 1 Image");

        if (imageObjOne != null)
        {
            Image uiImage1 = imageObjOne.GetComponent<Image>();

            if (uiImage1 != null)
            {
                uiImage1.sprite = iconOne;
            }
        }
        else
        {
            Debug.LogWarning("LevelUpMenu: Could not find 'Upgrade 1 Image' in the scene");

        }

        //finds the uprgade 2 img in the scene and changes it to the first option

        GameObject imageObjTwo = GameObject.Find("Upgrade 2 Image");

        if (imageObjTwo != null)
        {
            Image uiImage2 = imageObjTwo.GetComponent<Image>();

            if (uiImage2 != null)
            {
                uiImage2.sprite = iconTwo;
            }
        }
        else
        {
            Debug.LogWarning("LevelUpMenu: Could not find 'Upgrade 2 Image' in the scene");

        }


        //finds the uprgade 3 img in the scene and changes it to the first option

        GameObject imageObjThree = GameObject.Find("Upgrade 3 Image");

        if (imageObjThree != null)
        {
            Image uiImage3 = imageObjThree.GetComponent<Image>();

            if (uiImage3 != null)
            {
                uiImage3.sprite = upgradeIcons[choiceThreeNo];
            }
        }
        else
        {
            Debug.LogWarning("LevelUpMenu: Could not find 'Upgrade 3 Image' in the scene");

        }



    }

    public void UpgradeStat1()
    {
        ApplyUpgrade(choiceOne);
    }

    public void UpgradeStat2()
    {
        ApplyUpgrade(choiceTwo);
    }

    public void UpgradeStat3()
    {
        ApplyUpgrade(choiceThree);
    }

    private void ApplyUpgrade(string selectedChoice)
    {
        ResumeLevelMenu();
        if (selectedChoice == "Attack Damage")
        {
            singleMeleeAutoAttack.damage += 1;
            Debug.Log("LevelUpMenu: Attack Damage Upgraded");
        }
        else if (selectedChoice == "Attack Speed")
        {
            singleMeleeAutoAttack.cooldown *= 0.9f;
            Debug.Log("LevelUpMenu: Attack Cooldown Upgraded");
        }
        else if (selectedChoice == "Move Speed")
        {
            playerMovement.moveSpeed *= 1.1f;
            Debug.Log("LevelUpMenu: Move Speed Upgraded");
        }
        else if (selectedChoice == "Ultimate Cooldown")
        {
            singleMeleeAutoAttack.ultimateCooldown *= 0.9f;
            Debug.Log("LevelUpMenu: Ultimate Cooldown Upgraded");
        }
        else if (selectedChoice == "Roll Distance")
        {
            
            playerMovement.rollSpeed *= 1.15f;
            Debug.Log("LevelUpMenu: Roll Distance Upgraded");
        }
        
    }


}