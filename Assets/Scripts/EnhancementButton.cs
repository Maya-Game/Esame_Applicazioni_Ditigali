using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnhancementButton : MonoBehaviour
{
    public Button enhancementButton;
    public TextMeshProUGUI costText;
    public Image buttonInternalIcon;
    public Cannon cannon;
    
    public int cost = 20;
    public void Awake()
    {
        costText.text = cost.ToString();
    }
    public void SetInteractable(bool interactable)
    {
        enhancementButton.interactable = interactable;
        if (interactable)
        {
            buttonInternalIcon.color = Color.white;
        }
        else
        {
            buttonInternalIcon.color = new Color(1, 1, 1, 0.3f);
        }
    }
}