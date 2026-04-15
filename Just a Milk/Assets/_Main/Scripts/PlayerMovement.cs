using System;
using UnityEngine;

[Serializable]
public class PlayerMovement
{
    public event Action<bool> OnMove;

    private readonly float _moveSpeed;
    private readonly CharacterController _controller;
    private readonly InputManager _inputManager;

    private Vector2 _currentInput;

    public PlayerMovement(InputManager inputManager, CharacterController controller, float moveSpeed)
    {
        _inputManager = inputManager;
        _controller = controller;
        _moveSpeed = moveSpeed;
    }

    public void Initialize() => _inputManager.OnMoveInput += GetCurrentInput;

    public void Deinitialize() => _inputManager.OnMoveInput -= GetCurrentInput;

    public void Update() => _controller.SimpleMove(GetMoveVelocity());

    private void GetCurrentInput(Vector2 inputVector) => _currentInput = inputVector;

    private Vector3 GetMoveVelocity()
    {
        if (_currentInput == Vector2.zero)
        {
            OnMove?.Invoke(false);
            return Vector3.zero;
        }

        Vector3 moveDirection = _controller.transform.forward * _currentInput.y + _controller.transform.right * _currentInput.x;

        if (moveDirection.sqrMagnitude > 1.0f)
            moveDirection.Normalize();

        OnMove?.Invoke(true);
        
        return moveDirection * _moveSpeed;
    }
}