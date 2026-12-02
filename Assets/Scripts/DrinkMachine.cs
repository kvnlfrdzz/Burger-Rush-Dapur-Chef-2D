using UnityEngine;
using UnityEngine.UI;

public class DrinkMachine : MonoBehaviour
{
    [Header("UI Elements")]
    public Image drinkImage;
    public Button btnPourDrink;
    public Button btnTrashDrink;
    public Text drinkStatusText;

    [Header("State")]
    public bool hasDrink = false;

    private void Start()
    {
        if (btnPourDrink != null) btnPourDrink.onClick.AddListener(PourDrink);
        if (btnTrashDrink != null) btnTrashDrink.onClick.AddListener(TrashDrink);
        UpdateVisuals();
    }

    public void PourDrink()
    {
        if (hasDrink) return;

        hasDrink = true;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlop();
        if (CookingGameManager.Instance != null)
            CookingGameManager.Instance.ShowFloatingText("Es Jeruk Segar Siap!", transform.position, new Color(1f, 0.6f, 0.1f));
        UpdateVisuals();
    }

    public void TrashDrink()
    {
        if (!hasDrink) return;

        hasDrink = false;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayBuzz();
        UpdateVisuals();
    }

    public void ConsumeDrink()
    {
        hasDrink = false;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (drinkImage != null)
        {
            Color c = drinkImage.color;
            c.a = hasDrink ? 1f : 0.35f;
            drinkImage.color = c;
        }

        if (drinkStatusText != null)
        {
            drinkStatusText.text = hasDrink ? "Es Jeruk Siap Disajikan" : "Klik untuk Tuang Minuman";
        }
    }
}
