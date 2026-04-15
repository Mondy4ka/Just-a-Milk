using System;
using UnityEngine;

[Serializable]
public class PlayerCamera
{
    private readonly float _sensitivity;
    private readonly float _maxYAngle;
    private readonly Transform _verticalAxis;
    private readonly Transform _horizontalAxis;
    private readonly InputManager _inputManager;

    private float _rotationX;

    public PlayerCamera(InputManager inputManager, float sensitivity, float maxYAngle, Transform verticalAxis, Transform horizontalAxis)
    {
        _sensitivity = sensitivity;
        _maxYAngle = maxYAngle;
        _verticalAxis = verticalAxis;
        _horizontalAxis = horizontalAxis;
        _inputManager = inputManager;
    }

    public void Initialize()
    {
        _inputManager.SetCursorActive(false);
        _inputManager.OnMouseInput += RotateCamera;
    }

    public void Deinitialize() => _inputManager.OnMouseInput -= RotateCamera;

    private void RotateCamera(Vector2 mouseInput)
    {
        _horizontalAxis.Rotate(_sensitivity * mouseInput.x * Vector3.up);

        _rotationX -= mouseInput.y * _sensitivity;
        _rotationX = Mathf.Clamp(_rotationX, -_maxYAngle, _maxYAngle);

        _verticalAxis.localRotation = Quaternion.Euler(_rotationX, 0.0f, 0.0f);
    }
}