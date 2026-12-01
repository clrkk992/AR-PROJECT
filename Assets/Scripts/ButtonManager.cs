using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    public Button button1; // Assign in Inspector
    public Button button2; // Assign in Inspector

    void Start()
    {
        // Add listener for button1
        button1.onClick.AddListener(OnButton1Click);
    }

    void OnButton1Click()
    {
        // Disable button1 and enable button2
        button1.gameObject.SetActive(false);
        button2.gameObject.SetActive(true);
    }
}
