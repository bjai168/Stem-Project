using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Level 1 (Part 1)");
    }

    public void OpenLevels()
    {
        SceneManager.LoadScene("Level selection");
    }

    public void Credits()
    {
        SceneManager.LoadScene("Credits");
    }
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void GoTolevel1b()
    {
        SceneManager.LoadScene("Level 1 (Part 2)");
    }
    public void GoTolevel2a()
    {
        SceneManager.LoadScene("Level 2 (Part 1)");
    }
    public void GoTolevel2b()
    {
        SceneManager.LoadScene("Level 2 (Part 2)");
    }
}
