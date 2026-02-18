using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public TextMeshProUGUI moneyAmount;
    public GameObject gameOverPanel;

    public List<EnhancementButton> enhancementButtons = new List<EnhancementButton>();


    private void Awake()
    {
        gameOverPanel.SetActive(false);
    }

    public void UpdateScore(int score)
    {
        moneyAmount.text = score.ToString();

        foreach (EnhancementButton tb in enhancementButtons)
        {
            if (score < tb.cost)
            {
                tb.SetInteractable(false);
            }
            else
            {
                tb.SetInteractable(true);
            }
        }
    }
    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }
}
