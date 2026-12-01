using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    private Stack<string> previousScenes = new Stack<string>();

    // Call this method to load a new scene
    public void LoadScene(string sceneName)
    {
        // Store the current scene in the stack
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene != sceneName)
        {
            previousScenes.Push(currentScene);
            SceneManager.LoadScene(sceneName);
        }
    }

    // Call this method to return to the previous scene
    public void LoadPreviousScene()
    {
        if (previousScenes.Count > 0)
        {
            string previousScene = previousScenes.Pop();
            SceneManager.LoadScene(previousScene);
        }
        else
        {
            Debug.LogWarning("No previous scene to load.");
        }
    }
}