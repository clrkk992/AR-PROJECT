using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotateScaleAR : MonoBehaviour
{
    [SerializeField] private InputAction pressed, axis;
    [SerializeField] private float speed = 1;
    [SerializeField] private bool inverted;

    private Transform cam;
    private Vector2 rotation;
    private bool rotateAllowed;

    private Camera mainCamera;
    private Vector2 initialTouchDistance;
    private float initialScale;

    public GameObject Object;
    public float scaleSpeed = 0.03f;
    public Vector3 minScale = new Vector3(0.1f, 0.1f, 0.1f);
    public Vector3 maxScale = new Vector3(2f, 2f, 2f);

    void Start()
    {
        // Get the main camera
        mainCamera = Camera.main;

        // Ensure that we start with the correct active state
        UpdateActiveState();
    }

    void Update()
    {
        // Ensure that we start with the correct active state
        UpdateActiveState();

        // Only process input if the object is active
        if (gameObject.activeSelf) // Check if this GameObject is active
        {
            HandleInput();
        }
    }

    private void HandleInput()
    {
        // Check for mouse scroll input to scale the object
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput != 0)
        {
            ScaleObject(scrollInput > 0 ? scaleSpeed : -scaleSpeed);
        }

        // Check for pinch input on mobile (scaling)
        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            // Calculate the distance between the two touches
            float currentDistance = Vector2.Distance(touch0.position, touch1.position);
            float previousDistance = Vector2.Distance(touch0.position - touch0.deltaPosition, touch1.position - touch1.deltaPosition);

            // Determine the scale change
            float pinchAmount = currentDistance - previousDistance;
            ScaleObject(pinchAmount * scaleSpeed);
        }
    }

    private void ScaleObject(float scaleChange)
    {
        Vector3 newScale = Object.transform.localScale + new Vector3(scaleChange, scaleChange, scaleChange);
        // Clamp the scale to the specified limits
        newScale.x = Mathf.Clamp(newScale.x, minScale.x, maxScale.x);
        newScale.y = Mathf.Clamp(newScale.y, minScale.y, maxScale.y);
        newScale.z = Mathf.Clamp(newScale.z, minScale.z, maxScale.z);

        Object.transform.localScale = newScale;
    }

    private void Awake()
    {
        if (gameObject.activeSelf)
        {
            cam = Camera.main.transform;
            pressed.Enable();
            axis.Enable();
            pressed.performed += _ => StartCoroutine(Rotate());
            pressed.canceled += _ => rotateAllowed = false;
            axis.performed += context => rotation = context.ReadValue<Vector2>();
        }
    }

    private IEnumerator Rotate()
    {
        rotateAllowed = true;
        while (rotateAllowed)
        {
            // apply rotation
            rotation *= speed;
            Object.transform.Rotate(Vector3.up * (inverted ? 1 : -1), rotation.x, Space.World);
            yield return null;
        }
    }

    // This method will be automatically called when the object is set active or inactive
    private void UpdateActiveState()
    {
        if (!gameObject.activeSelf)
        {
            // If inactive, stop any ongoing rotation coroutine
            rotateAllowed = false;
            StopAllCoroutines();
        }
    }
}
