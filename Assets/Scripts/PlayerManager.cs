using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public PlayerUI playerUI;

    public int startingMoney = 0;
    int money = 0;

    public void Awake()
    {

        money = startingMoney;
        playerUI.UpdateScore(money);
    }

    public void GainMoney(int amount)
    {
        money += amount;
        playerUI.UpdateScore(money);
    }
    public bool SpendMoney(int amount)
    {
        if (money < amount)
        {
            return false;
        }
        money -= amount;
        playerUI.UpdateScore(money);
        return true;
    }
}
