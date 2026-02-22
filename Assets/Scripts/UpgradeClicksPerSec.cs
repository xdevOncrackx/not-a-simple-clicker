using TMPro;
using UnityEngine;

public class UpgradeClicksPerSec : MonoBehaviour
{
    public int clicksPerSecond = 0;
    public float timer = 0f;
    [SerializeField] private Click clicker;
    [SerializeField] private TMP_Text upgradeCostText;

    [SerializeField] private int startCost = 15;
    [SerializeField] private float costMultiplier = 1.2f;
    private float autoClickTimer = 1f;

    private int currentCost;

    private void Start()
    {
        currentCost = startCost;
        UpdateUI();
    }

    public void BuyUpgrade()
    {
        if (clicker.ClickCounter < currentCost)
            return;
        
        clicker.ClickCounter -= currentCost;
        if (clicksPerSecond == 0)
        {
            clicksPerSecond = 1;
        }
        
        
        currentCost = Mathf.CeilToInt(currentCost * costMultiplier);

        clicker.UpdateUI();
        UpdateUI();
        autoClickTimer -= 0.1f;
    }

    private void UpdateUI()
    {
        if (upgradeCostText != null)
            upgradeCostText.text = "Cost: " + currentCost;
        
    }

    private void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        if (timer < autoClickTimer) 
        {
            
            return;
        }
        timer = 0f;
        
        clicker.ClickCounter += clicksPerSecond;
        clicker.UpdateUI();
        
    }
}
