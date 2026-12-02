using UnityEngine;
using UnityEngine.UI;

public class CookingPan : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite rawSprite;
    public Sprite cookedSprite;
    public Sprite burntSprite;

    [Header("UI Elements")]
    public Image pattyImage;
    public Slider progressBar;
    public Image progressFill;
    public Text statusText;
    public Button panButton;
    public Image panHighlight;

    [Header("Settings")]
    public float cookDuration = 3.5f;
    public float burntDuration = 4.5f;

    [Header("State")]
    public PanState currentState = PanState.Empty;
    private float currentTimer = 0f;

    [Header("References")]
    public AssemblyPlate assemblyPlate;

    private void Start()
    {
        if (panButton != null)
            panButton.onClick.AddListener(OnPanClicked);
        UpdateVisuals();
    }

    private void Update()
    {
        if (currentState == PanState.Cooking)
        {
            currentTimer += Time.deltaTime;
            if (progressBar != null)
                progressBar.value = Mathf.Clamp01(currentTimer / cookDuration);

            if (currentTimer >= cookDuration)
            {
                currentState = PanState.Cooked;
                currentTimer = 0f;
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.StopSizzle();
                    SoundManager.Instance.PlayPlop();
                }
                UpdateVisuals();
            }
        }
        else if (currentState == PanState.Cooked)
        {
            currentTimer += Time.deltaTime;
            if (progressBar != null)
                progressBar.value = Mathf.Clamp01(1f - (currentTimer / burntDuration));

            // Pulse highlight while ready
            if (panHighlight != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f);
                panHighlight.color = (currentTimer > burntDuration * 0.65f)
                    ? new Color(1f, 0.2f, 0.2f, pulse * 0.8f) // red warning near burnt
                    : new Color(1f, 0.85f, 0.1f, pulse * 0.8f); // gold ready
            }

            if (currentTimer > burntDuration * 0.65f && statusText != null)
            {
                statusText.text = "AWAS GOSONG! (Klik Cepat!)";
                statusText.color = new Color(1f, 0.3f, 0.3f);
            }

            if (currentTimer >= burntDuration)
            {
                currentState = PanState.Burnt;
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlayBuzz();
                }
                UpdateVisuals();
            }
        }
    }

    public void CookMeat()
    {
        if (currentState != PanState.Empty) return;

        currentState = PanState.Cooking;
        currentTimer = 0f;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayPlop();
            SoundManager.Instance.StartSizzle();
        }
        UpdateVisuals();
    }

    public void OnPanClicked()
    {
        if (currentState == PanState.Empty)
        {
            CookMeat();
        }
        else if (currentState == PanState.Cooking)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Masih Dimasak, tunggu matang!", transform.position, Color.yellow);
        }
        else if (currentState == PanState.Cooked)
        {
            // Try transfer to plate
            if (assemblyPlate != null && assemblyPlate.CanAddPatty())
            {
                assemblyPlate.AddPatty();
                currentState = PanState.Empty;
                currentTimer = 0f;
                UpdateVisuals();
            }
            else
            {
                if (CookingGameManager.Instance != null)
                    CookingGameManager.Instance.ShowFloatingText("Piring Penuh / Belum Siap!", transform.position, Color.white);
            }
        }
        else if (currentState == PanState.Burnt)
        {
            // Dump burnt meat to trash
            currentState = PanState.Empty;
            currentTimer = 0f;
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayBuzz();

            if (CookingGameManager.Instance != null)
            {
                CookingGameManager.Instance.ShowFloatingText("Daging Gosong Dibuang!", transform.position, new Color(1f, 0.3f, 0.3f));
                CookingGameManager.Instance.RecordBurnt();
            }
            UpdateVisuals();
        }
    }

    private void UpdateVisuals()
    {
        if (panHighlight != null)
            panHighlight.gameObject.SetActive(currentState == PanState.Cooked);

        switch (currentState)
        {
            case PanState.Empty:
                if (pattyImage != null) pattyImage.gameObject.SetActive(false);
                if (progressBar != null) progressBar.gameObject.SetActive(false);
                if (statusText != null)
                {
                    statusText.text = "Klik untuk Masak Daging";
                    statusText.color = Color.white;
                }
                break;

            case PanState.Cooking:
                if (pattyImage != null)
                {
                    pattyImage.gameObject.SetActive(true);
                    pattyImage.sprite = rawSprite;
                }
                if (progressBar != null)
                {
                    progressBar.gameObject.SetActive(true);
                    progressBar.value = currentTimer / cookDuration;
                }
                if (progressFill != null)
                    progressFill.color = new Color(0.2f, 0.85f, 0.2f);
                if (statusText != null)
                {
                    statusText.text = "Sedang Dimasak... (3s)";
                    statusText.color = Color.white;
                }
                break;

            case PanState.Cooked:
                if (pattyImage != null)
                {
                    pattyImage.gameObject.SetActive(true);
                    pattyImage.sprite = cookedSprite;
                }
                if (progressBar != null)
                {
                    progressBar.gameObject.SetActive(true);
                    progressBar.value = 1f - (currentTimer / burntDuration);
                }
                if (progressFill != null)
                    progressFill.color = new Color(1f, 0.85f, 0.1f);
                if (statusText != null)
                {
                    statusText.text = "MATANG! (Klik untuk Pindah)";
                    statusText.color = new Color(1f, 0.9f, 0.2f);
                }
                break;

            case PanState.Burnt:
                if (pattyImage != null)
                {
                    pattyImage.gameObject.SetActive(true);
                    pattyImage.sprite = burntSprite;
                }
                if (progressBar != null) progressBar.gameObject.SetActive(false);
                if (statusText != null)
                {
                    statusText.text = "GOSONG! (Klik Buang)";
                    statusText.color = new Color(1f, 0.35f, 0.35f);
                }
                break;
        }
    }
}
