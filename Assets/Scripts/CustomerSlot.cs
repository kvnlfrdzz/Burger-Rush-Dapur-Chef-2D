using UnityEngine;
using UnityEngine.UI;

public class CustomerSlot : MonoBehaviour
{
    [Header("Customer Visuals")]
    public Image customerImage;
    public GameObject orderBubble;
    public Image orderFoodIcon;
    public Text orderNameText;
    public Text orderPriceText;

    [Header("Patience Bar")]
    public Slider patienceSlider;
    public Image patienceFill;

    [Header("Ready Highlight & Hint")]
    public GameObject readyGlow;
    public Text readyHintText;

    [Header("Interactive Button")]
    public Button serveButton;

    [Header("Customer State")]
    public CustomerState state = CustomerState.Empty;
    public OrderRecipe requestedRecipe = OrderRecipe.None;
    public int orderPrice = 25000;
    public float patienceTime = 38f;
    private float currentPatience = 0f;

    [Header("Sprites for Orders")]
    public Sprite sprBurgerSimple;
    public Sprite sprBurgerCheese;
    public Sprite sprBurgerDeluxe;
    public Sprite sprBurgerCombo;
    public Sprite sprComboDeluxe;
    public Sprite sprDrink;

    private void Start()
    {
        if (serveButton != null)
            serveButton.onClick.AddListener(OnServeClicked);

        ClearSlot();
    }

    private void Update()
    {
        if (state == CustomerState.Waiting)
        {
            currentPatience -= Time.deltaTime;
            float ratio = Mathf.Clamp01(currentPatience / patienceTime);

            if (patienceSlider != null)
                patienceSlider.value = ratio;

            if (patienceFill != null)
            {
                if (ratio > 0.5f)
                    patienceFill.color = new Color(0.2f, 0.85f, 0.2f);
                else if (ratio > 0.25f)
                    patienceFill.color = new Color(1f, 0.8f, 0.1f);
                else
                    patienceFill.color = new Color(0.95f, 0.2f, 0.2f);
            }

            if (currentPatience <= 0f)
            {
                OnPatienceExpired();
            }
        }
    }

    public void SpawnCustomer(Sprite charSprite, OrderRecipe recipe, int price, float patience)
    {
        state = CustomerState.Waiting;
        requestedRecipe = recipe;
        orderPrice = price;
        patienceTime = patience;
        currentPatience = patience;

        if (customerImage != null)
        {
            customerImage.gameObject.SetActive(true);
            customerImage.sprite = charSprite;
            customerImage.color = Color.white;
        }

        if (orderBubble != null)
            orderBubble.SetActive(true);

        if (orderPriceText != null)
            orderPriceText.text = $"Rp {price:N0}";

        if (orderNameText != null)
        {
            switch (recipe)
            {
                case OrderRecipe.BurgerSimple:
                    orderNameText.text = "Burger Klasik";
                    if (orderFoodIcon != null) orderFoodIcon.sprite = sprBurgerSimple;
                    break;
                case OrderRecipe.BurgerCheese:
                    orderNameText.text = "Burger Keju";
                    if (orderFoodIcon != null) orderFoodIcon.sprite = sprBurgerCheese;
                    break;
                case OrderRecipe.BurgerDeluxe:
                    orderNameText.text = "Burger Spesial";
                    if (orderFoodIcon != null) orderFoodIcon.sprite = sprBurgerDeluxe;
                    break;
                case OrderRecipe.DrinkOnly:
                    orderNameText.text = "Es Jeruk";
                    if (orderFoodIcon != null) orderFoodIcon.sprite = sprDrink;
                    break;
                case OrderRecipe.ComboCheese:
                    orderNameText.text = "Keju + Es Jeruk";
                    if (orderFoodIcon != null) orderFoodIcon.sprite = (sprBurgerCombo != null) ? sprBurgerCombo : sprBurgerCheese;
                    break;
                case OrderRecipe.ComboDeluxe:
                    orderNameText.text = "Spesial + Es Jeruk";
                    if (orderFoodIcon != null) orderFoodIcon.sprite = (sprComboDeluxe != null) ? sprComboDeluxe : sprBurgerDeluxe;
                    break;
            }
        }

        if (patienceSlider != null)
        {
            patienceSlider.gameObject.SetActive(true);
            patienceSlider.value = 1f;
        }

        SetReadyHighlight(false);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPlop();
    }

    public void SetReadyHighlight(bool isReady)
    {
        if (readyGlow != null)
            readyGlow.SetActive(isReady && state == CustomerState.Waiting);
        if (readyHintText != null)
            readyHintText.gameObject.SetActive(isReady && state == CustomerState.Waiting);
    }

    public void OnServeClicked()
    {
        if (state != CustomerState.Waiting) return;
        if (CookingGameManager.Instance != null)
            CookingGameManager.Instance.ServeToSlot(this);
    }

    public string GetOrderDescription()
    {
        switch (requestedRecipe)
        {
            case OrderRecipe.BurgerSimple: return "Burger Klasik";
            case OrderRecipe.BurgerCheese: return "Burger Keju";
            case OrderRecipe.BurgerDeluxe: return "Burger Spesial";
            case OrderRecipe.DrinkOnly: return "Es Jeruk Segar";
            case OrderRecipe.ComboCheese: return "Burger Keju + Es Jeruk";
            case OrderRecipe.ComboDeluxe: return "Burger Spesial + Es Jeruk";
            default: return "Pesanan";
        }
    }

    public bool CheckAndServe(OrderRecipe preparedBurger, bool preparedDrink, out bool consumedBurger, out bool consumedDrink)
    {
        consumedBurger = false;
        consumedDrink = false;

        if (state != CustomerState.Waiting) return false;

        bool isMatch = false;

        switch (requestedRecipe)
        {
            case OrderRecipe.BurgerSimple:
                if (preparedBurger == OrderRecipe.BurgerSimple)
                {
                    isMatch = true;
                    consumedBurger = true;
                }
                break;

            case OrderRecipe.BurgerCheese:
                if (preparedBurger == OrderRecipe.BurgerCheese)
                {
                    isMatch = true;
                    consumedBurger = true;
                }
                break;

            case OrderRecipe.BurgerDeluxe:
                if (preparedBurger == OrderRecipe.BurgerDeluxe)
                {
                    isMatch = true;
                    consumedBurger = true;
                }
                break;

            case OrderRecipe.DrinkOnly:
                if (preparedDrink)
                {
                    isMatch = true;
                    consumedDrink = true;
                }
                break;

            case OrderRecipe.ComboCheese:
                if (preparedBurger == OrderRecipe.BurgerCheese && preparedDrink)
                {
                    isMatch = true;
                    consumedBurger = true;
                    consumedDrink = true;
                }
                break;

            case OrderRecipe.ComboDeluxe:
                if (preparedBurger == OrderRecipe.BurgerDeluxe && preparedDrink)
                {
                    isMatch = true;
                    consumedBurger = true;
                    consumedDrink = true;
                }
                break;
        }

        if (isMatch)
        {
            state = CustomerState.Served;
            SetReadyHighlight(false);

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayDing();
                SoundManager.Instance.PlayCoin();
            }

            int bonusTip = (currentPatience / patienceTime > 0.5f) ? 5000 : 0;
            int totalEarned = orderPrice + bonusTip;

            if (CookingGameManager.Instance != null)
            {
                CookingGameManager.Instance.AddMoney(totalEarned);
                CookingGameManager.Instance.RecordServed();

                string msg = bonusTip > 0 ? $"+Rp {totalEarned:N0} (Cepat!)" : $"+Rp {totalEarned:N0}";
                CookingGameManager.Instance.ShowFloatingText(msg, transform.position, new Color(0.2f, 0.9f, 0.2f));
            }

            Invoke(nameof(ClearSlot), 1.2f);
            return true;
        }

        return false;
    }

    private void OnPatienceExpired()
    {
        state = CustomerState.LeavingAngry;
        SetReadyHighlight(false);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayBuzz();

        if (CookingGameManager.Instance != null)
        {
            CookingGameManager.Instance.ShowFloatingText("Kecewa Pergi! (-Rp 5.000)", transform.position, new Color(0.95f, 0.25f, 0.25f));
            CookingGameManager.Instance.AddMoney(-5000);
            CookingGameManager.Instance.ResetCombo();
        }

        if (customerImage != null)
            customerImage.color = new Color(1f, 0.5f, 0.5f);

        Invoke(nameof(ClearSlot), 1.0f);
    }

    public void ClearSlot()
    {
        state = CustomerState.Empty;
        requestedRecipe = OrderRecipe.None;

        if (customerImage != null)
            customerImage.gameObject.SetActive(false);

        if (orderBubble != null)
            orderBubble.SetActive(false);

        if (patienceSlider != null)
            patienceSlider.gameObject.SetActive(false);

        SetReadyHighlight(false);
    }
}
