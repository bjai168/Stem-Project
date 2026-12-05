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
}
