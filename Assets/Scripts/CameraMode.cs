using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CameraMode : MonoBehaviour
{
    public float zoomOutMin = 1;
    public float zoomOutMax = 8;

    private Vector2 previousTouch0Position;
    private Vector2 previousTouch1Position;

    [SerializeField] private float _mouseSensitivity = 3.0f;

    private float _rotationY;
    private float _rotationX;

    [SerializeField] private Transform _target;

    [SerializeField] private float _distanceFromTarget = 10.0f;

    private Vector3 _currentRotation;
    private Vector3 _smoothVelocity = Vector3.zero;

    [SerializeField] private float _smoothTime = 0.2f;
    [SerializeField] private Vector2 _rotationXMinMax = new Vector2(-90, 90);

    public bool rotating = false;

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        HandleRotation();

        // Zooming
        if (Input.touchCount == 2)
        {
            HandlePinchZoom();
        }
        zoom(Input.GetAxis("Mouse ScrollWheel"));
    }

    public void Rotate() 
    {
        rotating = true;
    }

    public void NotRotate()
    {
        rotating = false;
    }

    private void HandleRotation()
    {
        if (rotating == true) 
        {
            float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;

            _rotationY += mouseX;
            _rotationX -= mouseY;

            // Apply clamping for x rotation 
            _rotationX = Mathf.Clamp(_rotationX, _rotationXMinMax.x, _rotationXMinMax.y);

            Vector3 nextRotation = new Vector3(_rotationX, _rotationY);

            // Apply damping between rotation changes
            _currentRotation = Vector3.SmoothDamp(_currentRotation, nextRotation, ref _smoothVelocity, _smoothTime);
            transform.localEulerAngles = _currentRotation;

            // Substract forward vector of the GameObject to point its forward vector to the target
            transform.position = _target.position - transform.forward * _distanceFromTarget;
        }
       
    }

    private void HandlePinchZoom()
    {
        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);

        Vector2 touchZeroPrevPos = touch0.position - touch0.deltaPosition;
        Vector2 touchOnePrevPos = touch1.position - touch1.deltaPosition;

        float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
        float currentMagnitude = (touch0.position - touch1.position).magnitude;

        float difference = currentMagnitude - prevMagnitude;
        zoom(difference * 0.01f);
    }

    void zoom(float increment)
    {
        Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize - increment, zoomOutMin, zoomOutMax);
    }
}