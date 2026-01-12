using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private PlayerMoney playerMoney;

    private void OnEnable()
    {
        playerMoney.OnMoneyChanged += UpdateUI;
    }

    private void OnDisable()
    {
        playerMoney.OnMoneyChanged -= UpdateUI;
    }

    void UpdateUI(int amount)
    {
        moneyText.text = "$ " + amount;
    }
}
