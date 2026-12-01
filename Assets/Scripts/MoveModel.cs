using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class MoveModel : MonoBehaviour
{
    private Vector3 _initialObjectPosition;
    private Vector3 _initialMousePosition;
    private Camera _mainCamera;

    private bool _isDragging = false;
    public bool panning = false;

    void Start()
    {
        _mainCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButton(0)) // Single finger or mouse input
        {
            HandleMouseInput();
        }
        else if (Input.touchCount == 1) // Single touch input
        {
            HandleTouchInput();
        }
        else
        {
            // Reset dragging state if no input
            if (_isDragging)
            {
                _isDragging = false;
            }
        }
    }

    public void Pan()
    {
        panning = true;
    }

    public void NotPan()
    {
        panning = false;
    }

    private void HandleTouchInput()
    {
        if (panning)
        {
            Touch touch = Input.GetTouch(0);

            if (!_isDragging)
            {
                InitializeDragging(touch.position);
            }
            else
            {
                UpdateDragging(touch.position);
            }
        }
    }

    private void HandleMouseInput()
    {
        if (panning)
        {
            if (!_isDragging)
            {
                InitializeDragging(Input.mousePosition);
            }
            else
            {
                UpdateDragging(Input.mousePosition);
            }
        }
    }

    private void InitializeDragging(Vector3 position)
    {
        _initialObjectPosition = transform.position;
        _initialMousePosition = _mainCamera.ScreenToWorldPoint(new Vector3(position.x, position.y, _mainCamera.nearClipPlane));
        _isDragging = true;
    }

    private void UpdateDragging(Vector3 position)
    {
        Vector3 currentWorldPosition = _mainCamera.ScreenToWorldPoint(new Vector3(position.x, position.y, _mainCamera.nearClipPlane));
        Vector3 deltaPosition = currentWorldPosition - _initialMousePosition;

        // Move the object while allowing movement in X, Y, and Z
        transform.position = new Vector3(
            _initialObjectPosition.x + deltaPosition.x,
            _initialObjectPosition.y + deltaPosition.y,
            _initialObjectPosition.z + deltaPosition.z // Include Z-axis movement
        );
    }
}