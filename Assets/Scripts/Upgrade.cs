using System;
using System.Numerics;
using TMPro;
using UnityEngine;

public class Upgrade : MonoBehaviour
{
    public float timer = 0f;
    [SerializeField] private Click clicker;
    [SerializeField] private TMP_Text upgradeCostText;

    [SerializeField] private int startCost = 15;
    [SerializeField] private float costMultiplier = 1.2f;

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
        
        clicker.clicksPerClick += 0.1;
        
        currentCost = Mathf.CeilToInt(currentCost * costMultiplier);

        clicker.UpdateUI();
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (upgradeCostText != null)
            upgradeCostText.text = "Cost: " + currentCost;
    }
}