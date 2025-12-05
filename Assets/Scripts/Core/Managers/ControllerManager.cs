using UnityEngine;

public class ControllerManager : MonoBehaviour
{
    public static ControllerManager Instance;

    [Header("Keybinds")]
    public KeyCode restartKey = KeyCode.R;
    public KeyCode pauseKey = KeyCode.Escape;
    public KeyCode playKey = KeyCode.Space;

    private float moveInput = 0f;
    private bool jumpPressed = false;
    private bool glideHeld = false;
    private bool shootPressed = false;

    private bool isMobile => DeviceManager.Instance != null && DeviceManager.Instance.isMobileDevice;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {

        // if (!isMobile)
        // {
        //     moveInput = Input.GetAxisRaw("Horizontal");
        //     jumpPressed = Input.GetButtonDown("Jump");
        //     glideHeld = Input.GetKey(KeyCode.Space);
        //     shootPressed |= Input.GetKeyDown(KeyCode.J);
        // }



        moveInput = Input.GetAxisRaw("Horizontal");
        jumpPressed = Input.GetButtonDown("Jump");
        glideHeld = Input.GetKey(KeyCode.Space);
        shootPressed |= Input.GetKeyDown(KeyCode.J);


        if (Input.GetKeyDown(restartKey) && GameManager.Instance.hasStarted)
            GameEvents.EventGameRestart();

        if (Input.GetKeyDown(playKey))
        {
            if (!GameManager.Instance.hasStarted)
                GameEvents.EventGameStart();
            else if (GameManager.Instance.isGameOver)
                GameEvents.EventGameRestart();
        }

        if (Input.GetKeyDown(pauseKey))
        {
            if (GameManager.Instance.hasStarted && !GameManager.Instance.isGameOver)
            {
                if (!GameManager.Instance.isPaused)
                {
                    UIManager.Instance.OpenPausePanel();
                    GameManager.Instance.PauseGame();
                }
                else
                {
                    GameManager.Instance.UnpauseGame();
                    UIManager.Instance.ClosePausePanel();
                }
            }
        }
    }


    public float GetMoveInput() => moveInput;

    public void SetMoveInput(float value) => moveInput = value;

    public bool GetJumpPressed()
    {
        bool temp = jumpPressed;
        jumpPressed = false;
        return temp;
    }

    public void SetJumpPressed(bool value) => jumpPressed = value;

    public bool GetGlideHeld() => glideHeld;

    public void SetGlideHeld(bool value) => glideHeld = value;

    public bool GetShootPressed()
    {
        bool temp = shootPressed;
        shootPressed = false;
        return temp;
    }

    public void SetShootPressed(bool value) => shootPressed = value;
}
