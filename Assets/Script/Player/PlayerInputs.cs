using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    public InputSystem_Actions inputs;

    public static Vector2 MoveInput;

    private void Awake()
    {
        inputs = new();
       
    }
    private void OnEnable()
    {
        inputs.Enable();
        inputs.Player.Movement.performed += OnMovementStart;
        inputs.Player.Movement.canceled += OnMovementFinish;

      /*  inputs.Player.Jump.performed += OnJumpStart;

        inputs.Player.Dash.performed += OnDashStart;
        inputs.Player.StepBack.performed += OnStepBack;*/
    }

  
    private void OnDisable()
    {
        // Siempre es buena práctica limpiar los eventos al deshabilitar
        inputs.Disable();
        inputs.Player.Movement.performed -= OnMovementStart;
        inputs.Player.Movement.canceled -= OnMovementFinish;
        /*inputs.Player.Jump.performed -= OnJumpStart;
        inputs.Player.Dash.performed -= OnDashStart;
        inputs.Player.StepBack.performed -= OnStepBack;*/
    }
    void Start()
    {
        
    }
    private void OnMovementStart(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }
    private void OnMovementFinish(InputAction.CallbackContext context)
    {
        MoveInput = Vector2.zero;
    }


}
