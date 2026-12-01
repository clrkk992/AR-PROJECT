using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideObject : MonoBehaviour
{
    public GameObject objectToHide; // Assign the GameObject you want to hide in the Inspector

    // This method can be linked to a UI button
    public void hideObject()
    {
        if (objectToHide != null)
        {
            objectToHide.SetActive(false); // Disable the GameObject, making it disappear
        }
    }
}