using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    private Image crosshairImage;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color interactColor = Color.green;

    void Start()
    {
        crosshairImage = GetComponent<Image>();
        crosshairImage.color = normalColor;
    }

    // Call this when looking at an interactable object
    public void SetInteract(bool canInteract)
    {
        crosshairImage.color = canInteract ? interactColor : normalColor;
    }
}
