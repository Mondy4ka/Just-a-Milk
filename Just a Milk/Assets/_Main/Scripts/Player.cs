using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    public PlayerMovement PlayerMovement { get; private set; }
    public PlayerCamera PlayerCamera { get; private set; }
    public PlayerInteractive PlayerInteractive { get; private set; }
    public PlayerHand PlayerHand { get; private set; }

    [Header("Movement Settings")]
    [SerializeField] private float _moveSpeed;
    
    [Header("Camera Settings")]
    [SerializeField] private float _sensitivity;
    [SerializeField] private float _maxYAngle;
    [SerializeField] private Transform _verticalAxis;
    [SerializeField] private Transform _horizontalAxis;

    [Header("Interaction Settings")]
    [SerializeField] private float _interactDistance;
    [SerializeField] private Transform _rayOrigin;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private Transform _handPosition;

    public void Initialize(InputManager inputManager)
    {
        PlayerMovement = new(inputManager, GetComponent<CharacterController>(), _moveSpeed);
        PlayerCamera = new(inputManager, _sensitivity, _maxYAngle, _verticalAxis, _horizontalAxis);
        PlayerHand = new(inputManager, _handPosition);
        PlayerInteractive = new(inputManager, PlayerHand, _interactDistance, _rayOrigin, _layerMask);

        PlayerMovement.Initialize();
        PlayerCamera.Initialize();
        PlayerInteractive.Initialize();
        PlayerHand.Initialize();
    }

    private void Update()
    {
        PlayerMovement.Update();
        PlayerInteractive.Update();
    }

    private void OnDestroy()
    {
        PlayerMovement.Deinitialize();
        PlayerInteractive.Deinitialize();
        PlayerHand.Deinitialize();
        PlayerCamera.Deinitialize();
    }
}