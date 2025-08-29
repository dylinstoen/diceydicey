using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            EventBus<RequestRollEvent>.Raise(new RequestRollEvent {});
        }
    }
}
