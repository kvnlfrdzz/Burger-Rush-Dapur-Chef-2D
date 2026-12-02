using UnityEngine;
using UnityEngine.UI;

public class AssemblyPlate : MonoBehaviour
{
    [Header("Ingredient Visuals on Plate")]
    public Image imgBottomBun;
    public Image imgPatty;
    public Image imgCheese;
    public Image imgLettuce;
    public Image imgTomato;
    public Image imgTopBun;

    [Header("Ingredient State")]
    public bool hasBottomBun = true;
    public bool hasPatty = false;
    public bool hasCheese = false;
    public bool hasLettuce = false;
    public bool hasTomato = false;
    public bool hasTopBun = false;

    [Header("Buttons")]
    public Button btnAddCheese;
    public Button btnAddLettuce;
    public Button btnAddTomato;
    public Button btnAddTopBun;
    public Button btnTrash;

    [Header("Status Text")]
    public Text burgerStatusText;

    private void Start()
    {
        if (btnAddCheese != null) btnAddCheese.onClick.AddListener(AddCheese);
        if (btnAddLettuce != null) btnAddLettuce.onClick.AddListener(AddLettuce);
        if (btnAddTomato != null) btnAddTomato.onClick.AddListener(AddTomato);
        if (btnAddTopBun != null) btnAddTopBun.onClick.AddListener(AddTopBun);
        if (btnTrash != null) btnTrash.onClick.AddListener(TrashPlate);

        ResetPlate();
    }

    public bool CanAddPatty()
    {
        return !hasPatty && !hasTopBun;
    }

    public void AddPatty()
    {
        if (!CanAddPatty()) return;
        hasPatty = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
        UpdatePlateVisuals();

        if (CookingGameManager.Instance != null)
            CookingGameManager.Instance.ShowFloatingText("Daging Masuk! Tambah Topping / Tutup Roti.", transform.position + Vector3.up * 30f, Color.white);
    }

    public void AddCheese()
    {
        if (!hasPatty)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Goreng daging di wajan dulu!", transform.position, Color.yellow);
            if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
            return;
        }
        if (hasTopBun)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Burger sudah ditutup roti!", transform.position, Color.yellow);
            return;
        }
        if (hasCheese)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Keju sudah ada!", transform.position, Color.white);
            return;
        }

        hasCheese = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
        UpdatePlateVisuals();
    }

    public void AddLettuce()
    {
        if (!hasPatty)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Goreng daging di wajan dulu!", transform.position, Color.yellow);
            if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
            return;
        }
        if (hasTopBun)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Burger sudah ditutup roti!", transform.position, Color.yellow);
            return;
        }
        if (hasLettuce)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Selada sudah ada!", transform.position, Color.white);
            return;
        }

        hasLettuce = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
        UpdatePlateVisuals();
    }

    public void AddTomato()
    {
        if (!hasPatty)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Goreng daging di wajan dulu!", transform.position, Color.yellow);
            if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
            return;
        }
        if (hasTopBun)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Burger sudah ditutup roti!", transform.position, Color.yellow);
            return;
        }
        if (hasTomato)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Tomat sudah ada!", transform.position, Color.white);
            return;
        }

        hasTomato = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
        UpdatePlateVisuals();
    }

    public void AddTopBun()
    {
        if (!hasPatty)
        {
            if (CookingGameManager.Instance != null)
                CookingGameManager.Instance.ShowFloatingText("Goreng & taruh daging dulu!", transform.position, Color.yellow);
            if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
            return;
        }
        if (hasTopBun) return;

        hasTopBun = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
        UpdatePlateVisuals();

        if (CookingGameManager.Instance != null)
        {
            OrderRecipe r = GetCurrentBurgerRecipe();
            string name = r == OrderRecipe.BurgerDeluxe ? "Burger Spesial!" : (r == OrderRecipe.BurgerCheese ? "Burger Keju!" : "Burger Klasik!");
            CookingGameManager.Instance.ShowFloatingText($"{name} Siap Disajikan!", transform.position + Vector3.up * 40f, new Color(0.2f, 0.9f, 0.2f));
            CookingGameManager.Instance.CheckCustomerMatchingHighlights();
        }
    }

    public void TrashPlate()
    {
        if (!hasPatty && !hasCheese && !hasLettuce && !hasTomato && !hasTopBun) return;

        ResetPlate();
        if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
        if (CookingGameManager.Instance != null)
        {
            CookingGameManager.Instance.ShowFloatingText("Piring Direset Bersih!", transform.position, new Color(1f, 0.4f, 0.4f));
            CookingGameManager.Instance.CheckCustomerMatchingHighlights();
        }
    }

    public void ResetPlate()
    {
        hasBottomBun = true;
        hasPatty = false;
        hasCheese = false;
        hasLettuce = false;
        hasTomato = false;
        hasTopBun = false;
        UpdatePlateVisuals();
    }

    public OrderRecipe GetCurrentBurgerRecipe()
    {
        if (!hasBottomBun || !hasPatty || !hasTopBun)
            return OrderRecipe.None;

        if (hasCheese && hasLettuce && hasTomato)
            return OrderRecipe.BurgerDeluxe;

        if (hasCheese)
            return OrderRecipe.BurgerCheese;

        return OrderRecipe.BurgerSimple;
    }

    private void UpdatePlateVisuals()
    {
        if (imgBottomBun != null) imgBottomBun.gameObject.SetActive(hasBottomBun);
        if (imgPatty != null) imgPatty.gameObject.SetActive(hasPatty);
        if (imgCheese != null) imgCheese.gameObject.SetActive(hasCheese);
        if (imgLettuce != null) imgLettuce.gameObject.SetActive(hasLettuce);
        if (imgTomato != null) imgTomato.gameObject.SetActive(hasTomato);
        if (imgTopBun != null) imgTopBun.gameObject.SetActive(hasTopBun);

        if (burgerStatusText != null)
        {
            if (!hasPatty)
                burgerStatusText.text = "① Goreng & Taruh Daging";
            else if (!hasTopBun)
                burgerStatusText.text = "② Beri Topping & Klik Tutup Roti";
            else
            {
                OrderRecipe r = GetCurrentBurgerRecipe();
                if (r == OrderRecipe.BurgerDeluxe)
                    burgerStatusText.text = "★ Burger Spesial (Siap Disajikan!)";
                else if (r == OrderRecipe.BurgerCheese)
                    burgerStatusText.text = "★ Burger Keju (Siap Disajikan!)";
                else
                    burgerStatusText.text = "★ Burger Klasik (Siap Disajikan!)";
            }
        }
    }
}
