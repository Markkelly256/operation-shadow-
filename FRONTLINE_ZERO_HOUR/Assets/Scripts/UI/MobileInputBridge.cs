using UnityEngine;

public class MobileInputBridge : MonoBehaviour
{
    [SerializeField] private PlayerMotor playerMotor;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private CameraPerspectiveSwitcher cameraSwitcher;

    public void Move(Vector2 input)
    {
        if (playerMotor != null) playerMotor.SetMoveInput(input);
    }

    public void Look(Vector2 delta)
    {
        if (playerLook != null) playerLook.SetLookInput(delta);
    }

    public void SprintDown()
    {
        if (playerMotor != null) playerMotor.SetSprint(true);
    }

    public void SprintUp()
    {
        if (playerMotor != null) playerMotor.SetSprint(false);
    }

    public void Jump()
    {
        if (playerMotor != null) playerMotor.QueueJump();
    }

    public void SwitchCamera()
    {
        if (cameraSwitcher != null) cameraSwitcher.TogglePerspective();
    }
}
