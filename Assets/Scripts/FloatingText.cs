using UnityEngine;
using UnityEngine.UI;

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 60f;
    public float duration = 1.2f;
    private Text textComp;
    private float timer = 0f;
    private Color startColor;

    private void Awake()
    {
        textComp = GetComponent<Text>();
        if (textComp != null)
            startColor = textComp.color;
    }

    public void Setup(string text, Color color)
    {
        if (textComp == null) textComp = GetComponent<Text>();
        if (textComp != null)
        {
            textComp.text = text;
            textComp.color = color;
            startColor = color;
        }
    }

    private void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        timer += Time.deltaTime;

        if (textComp != null)
        {
            float alpha = Mathf.Clamp01(1f - (timer / duration));
            textComp.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
