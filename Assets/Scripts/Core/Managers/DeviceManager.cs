using UnityEngine;

public class DeviceManager : MonoBehaviour
{
    public static DeviceManager Instance;

    [Header("Device Info")]
    public bool isMobileDevice;
    public bool isDesktop;
    public int targetFPS = 60;
    public float currentFPS;

    private float deltaTime = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        DetectDevice();
        Application.targetFrameRate = targetFPS;
    }

    private void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        currentFPS = 1.0f / deltaTime;
    }

    private void DetectDevice()
    {
#if UNITY_ANDROID || UNITY_IOS
        isMobileDevice = true;
        isDesktop = false;
#else
        isMobileDevice = false;
        isDesktop = true;
#endif
    }

    public void PrintDeviceInfo()
    {
        Debug.Log($"Device: {(isMobileDevice ? "Mobile" : "Desktop")}, FPS: {currentFPS:F1}");
    }
}
