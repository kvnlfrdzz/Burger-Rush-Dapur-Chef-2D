using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CookingGameManager : MonoBehaviour
{
    public static CookingGameManager Instance { get; private set; }

    [Header("Game Settings")]
    public float shiftDuration = 100f;
    public int targetMoney = 150000;

    [Header("Customer Slots")]
    public CustomerSlot[] customerSlots;
    public Sprite[] customerSprites;

    [Header("Cooking Stations")]
    public AssemblyPlate assemblyPlate;
    public DrinkMachine drinkMachine;
    public CookingPan cookingPan;

    [Header("HUD UI")]
    public Text textMoney;
    public Text textTimer;
    public Text textCombo;
    public Text textTarget;
    public Button btnServeAll;
    public Text btnServeText;

    [Header("Navigation Buttons on HUD")]
    public Button btnOpenPause;
    public Button btnOpenHelp;
    public Button btnQuickQuit;

    [Header("Floating Text Prefab & Canvas")]
    public GameObject floatingTextPrefab;
    public Canvas mainCanvas;

    [Header("Pause Menu Panel")]
    public GameObject pausePanel;
    public Button btnResume;
    public Button btnPauseRestart;
    public Button btnPauseHelp;
    public Button btnPauseQuit;
    public Button btnPauseMute;
    public Text textPauseMute;

    [Header("Recipe / Help Guide Panel")]
    public GameObject recipeGuidePanel;
    public Button btnCloseHelp;

    [Header("Quit Confirmation Modal")]
    public GameObject quitModalPanel;
    public Button btnQuitYes;
    public Button btnQuitNo;

    [Header("End Shift / Victory Panel")]
    public GameObject endDayPanel;
    public Text endDayTitleText;
    public Text endDayMoneyText;
    public Text endDayServedText;
    public Text endDayRankText;
    public Image[] starImages;
    public Button btnPlayAgain;
    public Button btnQuitEnd;

    [Header("State")]
    public float timeRemaining;
    public int currentMoney = 0;
    public int customersServed = 0;
    public int burntCount = 0;
    public int comboCount = 0;
    public bool isGameActive = true;
    public bool isPaused = false;

    private float customerSpawnTimer = 1.0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Debug.Log("[CookingGameManager] Initialized successfully. Starting shift!");
        timeRemaining = shiftDuration;
        isGameActive = true;
        isPaused = false;
        Time.timeScale = 1f;

        currentMoney = 0;
        customersServed = 0;
        burntCount = 0;
        comboCount = 0;

        // Button Listeners
        if (btnServeAll != null) btnServeAll.onClick.AddListener(ServeAny);
        if (btnOpenPause != null) btnOpenPause.onClick.AddListener(TogglePause);
        if (btnOpenHelp != null) btnOpenHelp.onClick.AddListener(OpenRecipeGuide);
        if (btnQuickQuit != null) btnQuickQuit.onClick.AddListener(OpenQuitModal);

        if (btnResume != null) btnResume.onClick.AddListener(ResumeGame);
        if (btnPauseRestart != null) btnPauseRestart.onClick.AddListener(RestartGame);
        if (btnPauseHelp != null) btnPauseHelp.onClick.AddListener(OpenRecipeGuide);
        if (btnPauseQuit != null) btnPauseQuit.onClick.AddListener(QuitGame);
        if (btnPauseMute != null) btnPauseMute.onClick.AddListener(ToggleSoundMute);

        if (btnCloseHelp != null) btnCloseHelp.onClick.AddListener(CloseRecipeGuide);
        if (btnQuitYes != null) btnQuitYes.onClick.AddListener(QuitGame);
        if (btnQuitNo != null) btnQuitNo.onClick.AddListener(CloseQuitModal);

        if (btnPlayAgain != null) btnPlayAgain.onClick.AddListener(RestartGame);
        if (btnQuitEnd != null) btnQuitEnd.onClick.AddListener(QuitGame);

        // Hide modals initially
        if (pausePanel != null) pausePanel.SetActive(false);
        if (recipeGuidePanel != null) recipeGuidePanel.SetActive(false);
        if (quitModalPanel != null) quitModalPanel.SetActive(false);
        if (endDayPanel != null) endDayPanel.SetActive(false);

        UpdateHUD();
    }

    private void Update()
    {
        // ESC key to toggle Pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (quitModalPanel != null && quitModalPanel.activeSelf)
                CloseQuitModal();
            else if (recipeGuidePanel != null && recipeGuidePanel.activeSelf)
                CloseRecipeGuide();
            else
                TogglePause();
        }

        if (!isGameActive || isPaused) return;

        // Timer countdown
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndShift();
        }

        // Customer spawner
        customerSpawnTimer -= Time.deltaTime;
        if (customerSpawnTimer <= 0f)
        {
            TrySpawnCustomer();
            customerSpawnTimer = Random.Range(3.5f, 6.5f);
        }

        UpdateHUD();
        CheckCustomerMatchingHighlights();
    }

    public void CheckCustomerMatchingHighlights()
    {
        OrderRecipe currentBurger = (assemblyPlate != null) ? assemblyPlate.GetCurrentBurgerRecipe() : OrderRecipe.None;
        bool hasDrink = (drinkMachine != null && drinkMachine.hasDrink);

        bool anyMatch = false;

        if (customerSlots != null)
        {
            foreach (var slot in customerSlots)
            {
                if (slot != null && slot.state == CustomerState.Waiting)
                {
                    bool slotMatches = IsRecipeMatch(slot.requestedRecipe, currentBurger, hasDrink);
                    slot.SetReadyHighlight(slotMatches);
                    if (slotMatches) anyMatch = true;
                }
            }
        }

        if (btnServeText != null)
        {
            btnServeText.text = anyMatch ? "SAJIKAN! (SIAP)" : "SAJIKAN!";
        }
    }

    private bool IsRecipeMatch(OrderRecipe requested, OrderRecipe preparedBurger, bool preparedDrink)
    {
        switch (requested)
        {
            case OrderRecipe.BurgerSimple: return preparedBurger == OrderRecipe.BurgerSimple;
            case OrderRecipe.BurgerCheese: return preparedBurger == OrderRecipe.BurgerCheese;
            case OrderRecipe.BurgerDeluxe: return preparedBurger == OrderRecipe.BurgerDeluxe;
            case OrderRecipe.DrinkOnly: return preparedDrink;
            case OrderRecipe.ComboCheese: return preparedBurger == OrderRecipe.BurgerCheese && preparedDrink;
            case OrderRecipe.ComboDeluxe: return preparedBurger == OrderRecipe.BurgerDeluxe && preparedDrink;
            default: return false;
        }
    }

    private void TrySpawnCustomer()
    {
        List<CustomerSlot> freeSlots = new List<CustomerSlot>();
        foreach (var slot in customerSlots)
        {
            if (slot != null && slot.state == CustomerState.Empty)
            {
                freeSlots.Add(slot);
            }
        }

        if (freeSlots.Count == 0) return;

        CustomerSlot targetSlot = freeSlots[Random.Range(0, freeSlots.Count)];
        Sprite charSpr = (customerSprites != null && customerSprites.Length > 0)
            ? customerSprites[Random.Range(0, customerSprites.Length)]
            : null;

        int roll = Random.Range(0, 100);
        OrderRecipe recipe;
        int price;

        if (roll < 25)
        {
            recipe = OrderRecipe.BurgerSimple;
            price = 20000;
        }
        else if (roll < 55)
        {
            recipe = OrderRecipe.BurgerCheese;
            price = 28000;
        }
        else if (roll < 75)
        {
            recipe = OrderRecipe.DrinkOnly;
            price = 10000;
        }
        else if (roll < 90)
        {
            recipe = OrderRecipe.BurgerDeluxe;
            price = 38000;
        }
        else
        {
            recipe = OrderRecipe.ComboCheese;
            price = 42000;
        }

        float patience = Random.Range(35f, 45f);
        targetSlot.SpawnCustomer(charSpr, recipe, price, patience);
    }

    public void ServeToSlot(CustomerSlot slot)
    {
        if (!isGameActive || isPaused || slot == null) return;

        OrderRecipe burgerOnPlate = (assemblyPlate != null) ? assemblyPlate.GetCurrentBurgerRecipe() : OrderRecipe.None;
        bool hasDrink = (drinkMachine != null && drinkMachine.hasDrink);

        if (slot.CheckAndServe(burgerOnPlate, hasDrink, out bool consumedBurger, out bool consumedDrink))
        {
            if (consumedBurger && assemblyPlate != null)
                assemblyPlate.ResetPlate();
            if (consumedDrink && drinkMachine != null)
                drinkMachine.ConsumeDrink();

            comboCount++;
            if (comboCount > 1)
            {
                ShowFloatingText($"COMBO x{comboCount}!", slot.transform.position + Vector3.up * 40f, new Color(1f, 0.85f, 0.1f));
                AddMoney(comboCount * 2000);
            }

            CheckCustomerMatchingHighlights();
        }
        else
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
            string req = slot.GetOrderDescription();
            ShowFloatingText($"Pelanggan ini pesan: {req}!", slot.transform.position, new Color(1f, 0.35f, 0.35f));
            ResetCombo();
        }
    }

    public void ServeAny()
    {
        if (!isGameActive || isPaused) return;

        OrderRecipe burgerOnPlate = (assemblyPlate != null) ? assemblyPlate.GetCurrentBurgerRecipe() : OrderRecipe.None;
        bool hasDrink = (drinkMachine != null && drinkMachine.hasDrink);

        if (burgerOnPlate == OrderRecipe.None && !hasDrink)
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
            ShowFloatingText("Belum ada burger atau minuman di meja!", Vector3.zero, Color.yellow);
            return;
        }

        // Try find matching customer
        foreach (var slot in customerSlots)
        {
            if (slot != null && slot.state == CustomerState.Waiting)
            {
                if (slot.CheckAndServe(burgerOnPlate, hasDrink, out bool consumedBurger, out bool consumedDrink))
                {
                    if (consumedBurger && assemblyPlate != null)
                        assemblyPlate.ResetPlate();
                    if (consumedDrink && drinkMachine != null)
                        drinkMachine.ConsumeDrink();

                    comboCount++;
                    if (comboCount > 1)
                    {
                        ShowFloatingText($"COMBO x{comboCount}!", slot.transform.position + Vector3.up * 40f, new Color(1f, 0.85f, 0.1f));
                        AddMoney(comboCount * 2000);
                    }
                    CheckCustomerMatchingHighlights();
                    return;
                }
            }
        }

        if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
        ShowFloatingText("Tidak ada pelanggan yang memesan menu ini!", Vector3.zero, new Color(1f, 0.4f, 0.4f));
    }

    public void AddMoney(int amount)
    {
        currentMoney = Mathf.Max(0, currentMoney + amount);
        UpdateHUD();
    }

    public void RecordServed()
    {
        customersServed++;
        UpdateHUD();
    }

    public void RecordBurnt()
    {
        burntCount++;
        ResetCombo();
    }

    public void ResetCombo()
    {
        comboCount = 0;
        UpdateHUD();
    }

    public void ShowFloatingText(string message, Vector3 position, Color color)
    {
        if (floatingTextPrefab != null && mainCanvas != null)
        {
            GameObject ft = Instantiate(floatingTextPrefab, mainCanvas.transform);
            ft.transform.position = position;
            FloatingText comp = ft.GetComponent<FloatingText>();
            if (comp != null)
            {
                comp.Setup(message, color);
            }
        }
    }

    private void UpdateHUD()
    {
        if (textMoney != null)
            textMoney.text = $"Pendapatan: Rp {currentMoney:N0}";

        if (textTimer != null)
        {
            int min = Mathf.FloorToInt(timeRemaining / 60f);
            int sec = Mathf.FloorToInt(timeRemaining % 60f);
            textTimer.text = $"{min:00}:{sec:00}";
        }

        if (textTarget != null)
            textTarget.text = $"Target: Rp {targetMoney:N0}";

        if (textCombo != null)
        {
            if (comboCount > 1)
            {
                textCombo.gameObject.SetActive(true);
                textCombo.text = $"COMBO x{comboCount}!";
            }
            else
            {
                textCombo.gameObject.SetActive(false);
            }
        }
    }

    public void TogglePause()
    {
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
    }

    public void OpenRecipeGuide()
    {
        if (recipeGuidePanel != null) recipeGuidePanel.SetActive(true);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
    }

    public void CloseRecipeGuide()
    {
        if (recipeGuidePanel != null) recipeGuidePanel.SetActive(false);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
    }

    public void OpenQuitModal()
    {
        if (quitModalPanel != null) quitModalPanel.SetActive(true);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
    }

    public void CloseQuitModal()
    {
        if (quitModalPanel != null) quitModalPanel.SetActive(false);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
    }

    public void ToggleSoundMute()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ToggleMute();
            if (textPauseMute != null)
            {
                textPauseMute.text = SoundManager.Instance.isMuted ? "Suara: MATI (Klik Nyalakan)" : "Suara: NYALA (Klik Matikan)";
            }
        }
    }

    private void EndShift()
    {
        isGameActive = false;
        Time.timeScale = 1f;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopSizzle();
            SoundManager.Instance.PlayWin();
        }

        if (endDayPanel != null)
        {
            endDayPanel.SetActive(true);

            if (endDayTitleText != null)
            {
                endDayTitleText.text = currentMoney >= targetMoney ? "HARI SUKSES BESAR!" : "WAKTU SHIFT HABIS!";
            }

            if (endDayMoneyText != null)
                endDayMoneyText.text = $"Total Pendapatan: Rp {currentMoney:N0}";

            if (endDayServedText != null)
                endDayServedText.text = $"Pelanggan Puas: {customersServed} orang | Masakan Gosong: {burntCount}";

            int stars = 1;
            if (currentMoney >= targetMoney * 1.3f) stars = 3;
            else if (currentMoney >= targetMoney) stars = 2;

            if (endDayRankText != null)
            {
                if (stars == 3) endDayRankText.text = "Gelar: Master Chef Bintang Tiga!";
                else if (stars == 2) endDayRankText.text = "Gelar: Koki Restoran Hebat!";
                else endDayRankText.text = "Gelar: Koki Pemula!";
            }

            if (starImages != null)
            {
                for (int i = 0; i < starImages.Length; i++)
                {
                    if (starImages[i] != null)
                    {
                        starImages[i].color = (i < stars) ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.5f);
                    }
                }
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("[CookingGameManager] Quitting application.");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
