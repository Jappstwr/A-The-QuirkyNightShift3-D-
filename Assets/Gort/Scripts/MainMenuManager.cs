using System;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public bool isMainMenu;
    public bool isOptionsMenu;
    public bool isCreditsMenu;

    public GameObject MainMenu;
    public GameObject OptionsMenu;
    public GameObject CreditsMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isMainMenu = true;
        isOptionsMenu = false;
        isCreditsMenu = false;
    }

    // Update is called once per frame
    public void Return()
    {
        isMainMenu = true;
        isOptionsMenu = false;
        isCreditsMenu = false;
    }
    public void Options()
    {
        isMainMenu = false;
        isOptionsMenu = true;
        isCreditsMenu = false;
    }
    public void Credits()
    {
        isMainMenu = false;
        isOptionsMenu = false;
        isCreditsMenu = true;
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    void Update()
    {
        if (isMainMenu)
        {
            MainMenu.SetActive(true);
            OptionsMenu.SetActive(false);
            CreditsMenu.SetActive(false);
        }
        else if (isOptionsMenu)
        {
            MainMenu.SetActive(false);
            OptionsMenu.SetActive(true);
            CreditsMenu.SetActive(false);
        }
        else if (isCreditsMenu)
        {
            MainMenu.SetActive(false);
            OptionsMenu.SetActive(false);
            CreditsMenu.SetActive(true);

        }
    }
}
