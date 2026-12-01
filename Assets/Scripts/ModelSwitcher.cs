using System.Collections;
using System.Collections.Generic;
using TMPro; 
using UnityEngine;
using UnityEngine.UI; // Include for UI components

public class ModelSwitcher : MonoBehaviour
{
    public GameObject[] models; // Assign your 3D models in the inspector
    private int currentModelIndex = 0;

    public TextMeshProUGUI modelNameText; // Change this line
    public TextMeshProUGUI modelDescriptionText; // Change this line

    [TextArea]
    public string[] modelDescriptions; // Array for model descriptions

    private void Start()
    {
        // Show the first model at the start
        ShowModel(currentModelIndex);
    }

    public void ShowModel(int index)
    {
        if (index < 0 || index >= models.Length) return;

        // Hide the current model
        if (currentModelIndex != -1)
            models[currentModelIndex].SetActive(false);

        // Show the selected model
        currentModelIndex = index;
        models[currentModelIndex].SetActive(true);

        // Update UI Text components
        UpdateUIText();
    }

    private void UpdateUIText()
    {
        // Update the model name and description based on the current model
        if (modelNameText != null && modelDescriptionText != null)
        {
            modelNameText.text = models[currentModelIndex].name; // Use the GameObject's name
            modelDescriptionText.text = modelDescriptions[currentModelIndex]; // Use the description from the array
        }
    }
}

