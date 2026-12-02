using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    private PlayerInput_Actions playerInputActions;
    public event EventHandler OnClickAction;
    public event EventHandler OnRightClickAction;

    private void Awake()
    {
        playerInputActions = new PlayerInput_Actions();
        playerInputActions.Player.Enable();
        playerInputActions.Player.Click.performed += Click_performed;
        playerInputActions.Player.RightClick.performed += RightClick_performed;
    }

    private void Click_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnClickAction?.Invoke(this, EventArgs.Empty);
    }

    private void RightClick_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnRightClickAction?.Invoke(this, EventArgs.Empty);
    }
}
