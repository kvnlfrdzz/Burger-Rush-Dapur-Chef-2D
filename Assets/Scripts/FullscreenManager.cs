using UnityEngine;
using UnityEngine.UI;

public class FullscreenManager : MonoBehaviour
{
    public static FullscreenManager Instance { get; private set; }

    [Header("UI Reference")]
    public Button btnToggleFullscreen;
    public Text textFullscreenBtn;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (btnToggleFullscreen != null)
            btnToggleFullscreen.onClick.AddListener(ToggleFullscreen);

        UpdateButtonText();
    }

    private void Update()
    {
        // F11 or Alt+Enter to toggle fullscreen
        if (Input.GetKeyDown(KeyCode.F11) || ((Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) && Input.GetKeyDown(KeyCode.Return)))
        {
            ToggleFullscreen();
        }
    }

    public void ToggleFullscreen()
    {
        bool willBeFullscreen = !Screen.fullScreen;

        if (willBeFullscreen)
        {
            Resolution maxRes = Screen.currentResolution;
            Screen.SetResolution(maxRes.width, maxRes.height, FullScreenMode.FullScreenWindow);
            Debug.Log($"[FullscreenManager] Switched to FullScreenWindow: {maxRes.width}x{maxRes.height}");
        }
        else
        {
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            Debug.Log("[FullscreenManager] Switched to Windowed: 1280x720");
        }

        UpdateButtonText();

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPlop();
    }

    private void UpdateButtonText()
    {
        if (textFullscreenBtn != null)
        {
            textFullscreenBtn.text = Screen.fullScreen ? "❐ Window (F11)" : "⛶ Layar Penuh (F11)";
        }
    }
}
