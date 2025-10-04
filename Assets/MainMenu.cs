using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Loads Driving Game scene (index 1)
    public void PlayDriving()
    {
        SceneManager.LoadScene(1);
    }

    // Loads Flying Game scene (index 2)
    public void PlayFlying()
    {
        SceneManager.LoadScene(2);
    }

    // Loads Sumo Game scene (index 3)
    public void PlaySumo()
    {
        SceneManager.LoadScene(3);
    }

    // Quits the application
    public void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stops Play Mode in Editor
    #else
        Application.Quit(); // Quits the build
    #endif
        Debug.Log("Quit Game pressed");
    }
}