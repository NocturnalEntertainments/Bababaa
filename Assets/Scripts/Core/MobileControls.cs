using UnityEngine;

public class MobileControls : MonoBehaviour
{
    public static float Move;
    public static bool JumpPressed;
    public static bool JumpHeld;
    public static bool ShootPressed;

    private void LateUpdate()
    {
        JumpPressed = false;
        ShootPressed = false;
    }

    // Movement
    public void MoveLeftDown()  => Move = -1f;
    public void MoveLeftUp()    => Move = 0f;
    public void MoveRightDown() => Move = 1f;
    public void MoveRightUp()   => Move = 0f;

    // Jump
    public void JumpDown()
    {
        JumpPressed = true;
        JumpHeld = true;
    }

    public void JumpUp() => JumpHeld = false;

    // Shoot
    public void Shoot() => ShootPressed = true;
}
