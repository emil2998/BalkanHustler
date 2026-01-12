using System.Collections;
using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private PlayerMoney playerMoney;

    [Header("Slot Machine Effect")]
    [SerializeField] private float rollDuration = 0.5f; // duration of the roll
    [SerializeField] private int digitsPerSecond = 30;  // speed of the number rolling

    private Coroutine rollCoroutine;

    private void OnEnable()
    {
        playerMoney.OnMoneyChanged += UpdateUI;
    }

    private void OnDisable()
    {
        playerMoney.OnMoneyChanged -= UpdateUI;
    }
    /*
    void UpdateUI(int amount)
    {
        moneyText.text = "$ " + amount;
    }*/

    private void UpdateUI(int newAmount)
    {
        if (rollCoroutine != null)
            StopCoroutine(rollCoroutine);

        rollCoroutine = StartCoroutine(RollMoney(newAmount));
    }

    private IEnumerator RollMoney(int targetAmount)
    {
        // Parse current displayed amount
        int currentAmount = 0;
        if (!string.IsNullOrEmpty(moneyText.text))
        {
            string numeric = moneyText.text.Replace("$", "").Replace(" ", "");
            int.TryParse(numeric, out currentAmount);
        }

        float elapsed = 0f;

        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / rollDuration);
            // Smooth interpolation
            int displayAmount = Mathf.RoundToInt(Mathf.Lerp(currentAmount, targetAmount, t));
            moneyText.text = "$ " + displayAmount;
            yield return null;
        }

        // Ensure final value is exact
        moneyText.text = "$ " + targetAmount;
    }
}
