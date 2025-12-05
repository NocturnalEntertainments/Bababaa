using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private GameObject loadingScreen;

    [Header("Debug Only")]
    public bool isLoading = false;
    public bool isLevelInitialized = false;

    private Animator _loadingScreenAnim;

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

        if (loadingScreen != null)
            _loadingScreenAnim = loadingScreen.GetComponent<Animator>();
    }

    #region Public Methods

    public void GoToLevelID(int levelID)
    {
        isLevelInitialized = false;
        if (!isLoading)
            StartCoroutine(LoadLevelInt(levelID, 2f));
    }

    public void GoToLevelName(string levelName)
    {
        isLevelInitialized = false;
        if (!isLoading)
            StartCoroutine(LoadLevelString(levelName, 2f));
    }

    public void NextLevel()
    {
        isLevelInitialized = false;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (!isLoading)
            StartCoroutine(LoadLevelInt(currentSceneIndex + 1, 2f));
    }

    public void RestartLevel()
    {
        if (!isLoading)
            StartCoroutine(LoadLevelInt(SceneManager.GetActiveScene().buildIndex, 0f));
    }

    #endregion

    #region Private Coroutines

    private IEnumerator LoadLevelString(string levelName, float delay)
    {
        Time.timeScale = 1f;
        isLoading = true;

        if (_loadingScreenAnim != null)
            yield return StartCoroutine(PlayAnimationAndWait(_loadingScreenAnim, "Start"));

        yield return new WaitForSeconds(delay);

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(levelName);
        while (!loadOp.isDone)
            yield return null;

        if (_loadingScreenAnim != null)
            yield return StartCoroutine(PlayAnimationAndWait(_loadingScreenAnim, "End"));

        isLoading = false;
    }

    private IEnumerator LoadLevelInt(int levelIndex, float delay)
    {
        Time.timeScale = 1f;
        isLoading = true;

        if (_loadingScreenAnim != null)
            yield return StartCoroutine(PlayAnimationAndWait(_loadingScreenAnim, "Start"));

        yield return new WaitForSeconds(delay);

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(levelIndex);
        while (!loadOp.isDone)
            yield return null;

        if (_loadingScreenAnim != null)
            yield return StartCoroutine(PlayAnimationAndWait(_loadingScreenAnim, "End"));

        isLoading = false;
    }

    private IEnumerator PlayAnimationAndWait(Animator anim, string boolName)
    {
        // Set the bool to true to trigger animation
        anim.SetBool(boolName, true);

        yield return null;

        // Wait until Animator is in the state
        while (true)
        {
            AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
            if (state.IsName(boolName) && state.normalizedTime >= 1f)
                break;

            yield return null;
        }

        // Reset the bool to false so it can trigger again later
        anim.SetBool(boolName, false);
    }

    #endregion
}
