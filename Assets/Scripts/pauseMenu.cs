using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseMenu : MonoBehaviour
{

    public GameObject PauseMenu;

    public bool isPaused = false;

    void Start()
    {
        PauseMenu.SetActive(false);


    }
    

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("Bust a nut");
            if (isPaused)
            {
                Debug.Log("No bust a nut");

                ResumeGame();
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Debug.Log("No bust a nut pause");
                PauseGame();

            }


        }
        
    }

    public void PauseGame()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

    }

    public void ResumeGame()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

    }

    public void MainMenu ()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");

    }

    public void seeYa ()
    {

        Application.Quit();
    }


}
