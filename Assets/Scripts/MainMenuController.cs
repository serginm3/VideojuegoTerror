using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Intro"); 
        
        


    }

    public void BeginGame()
    {
        SceneManager.LoadScene("Game");


    }

    public void EndGame()
    {
        SceneManager.LoadScene("Menu");


    }

    public void QuitGame()
    {
        Application.Quit();


    }



}
