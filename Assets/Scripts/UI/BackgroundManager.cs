using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BackgroundManager : MonoBehaviour
{
    public static BackgroundManager Instance;

    public Image backgroundImage; 
    private Canvas backgroundCanvas; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            backgroundCanvas = GetComponentInChildren<Canvas>();

            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Add Start to handle the very first scene the game boots into
    private void Start()
    {
        // Manually run the setup for the current active scene
        if (Instance == this)
        {
            SetupCamera(Camera.main);
            LoadBackgroundForScene(SceneManager.GetActiveScene().name);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Find the main camera in the newly loaded scene.
        Camera newCamera = Camera.main;
        
        SetupCamera(newCamera);
        LoadBackgroundForScene(scene.name);
    }

    void SetupCamera(Camera cam)
    {
        if (backgroundCanvas == null) return;

        // 1. Try to use the camera passed in
        if (cam != null)
        {
            backgroundCanvas.worldCamera = cam;
        }
        // 2. If that failed, try to find ANY camera tagged "MainCamera"
        else 
        {
            GameObject mainCamObj = GameObject.FindGameObjectWithTag("MainCamera");
            if (mainCamObj != null)
            {
                backgroundCanvas.worldCamera = mainCamObj.GetComponent<Camera>();
            }
        }
        
        // 3. Force the plane distance so it stays behind the player
        if (backgroundCanvas.worldCamera != null)
        {
            backgroundCanvas.planeDistance = 100f; 
        }
    }

    public void LoadBackgroundForScene(string sceneName)
    {
        string bgName = "";

        if (sceneName == "Main Menu" || sceneName == "Level Select") 
            bgName = "Home";
        else if (sceneName.StartsWith("Level"))
            bgName = sceneName; 

        if (backgroundImage != null && !string.IsNullOrEmpty(bgName))
        {
            // CRITICAL: Files must be in Assets/Resources/Backgrounds/
            Sprite newBG = Resources.Load<Sprite>("Backgrounds/" + bgName);

            if (newBG != null)
                backgroundImage.sprite = newBG;
            else
                Debug.LogError($"[BackgroundManager] Could not find sprite in Resources/Backgrounds/{bgName}");
        }
    }

    private void OnDestroy()
    {
        // Ensure we don't unsubscribe if we are just destroying a duplicate instance
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}