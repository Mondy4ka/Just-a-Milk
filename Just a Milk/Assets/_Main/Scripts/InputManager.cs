using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public event Action<Vector2> OnMouseInput;
    public event Action<Vector2> OnMoveInput;
    public event Action OnInteractInput;
    public event Action OnDropInput;

    private Vector2 _lastMoveInput;

    private bool _isInputLocked;

    private void Update()
    {
        if (_isInputLocked) return;

        GetMoveInput();
        GetMouseInput();
        GetInteractInput();
        GetDropInput();
    }

    public void SetInputLock(bool isLocked) => _isInputLocked = isLocked;

    private void GetInteractInput()
    {
        if (Input.GetKeyDown(KeyCode.E) == false) return;

        OnInteractInput?.Invoke();
    }

    private void GetDropInput()
    {
        if (Input.GetKeyDown(KeyCode.Q) == false) return;

        OnDropInput?.Invoke();
    }

    private void GetMouseInput()
    {
        float horizontal = Input.GetAxis("Mouse X");
        float vertical = Input.GetAxis("Mouse Y");

        if (horizontal == 0.0f && vertical == 0.0f) return;

        OnMouseInput?.Invoke(new(horizontal, vertical));
    }

    private void GetMoveInput()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector2 inputVector = new(horizontal, vertical);

        if (inputVector == _lastMoveInput) return;

        _lastMoveInput = inputVector;
        OnMoveInput?.Invoke(_lastMoveInput);
    }

    public void SetCursorActive(bool isActive)
    {
        Cursor.visible = isActive;

        if (isActive)
            Cursor.lockState = CursorLockMode.None;
        else
            Cursor.lockState = CursorLockMode.Locked;
    }
}