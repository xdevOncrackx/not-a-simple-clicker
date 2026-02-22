using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InvSlotDisplay : MonoBehaviour
{
    private UpgradeSO upgrade;
    public Click clickScript;
    [SerializeField] private TMP_Text priceTMP;
    [SerializeField] private Image iconImg;

    public void CreateUpgrade(UpgradeSO item)
    {
        priceTMP.text = item.priceText;
        iconImg.sprite = item.itemIcon;
        upgrade = item;
    }

    public void BuyUpgrade()
    {
        if (upgrade.isUpgradingAutoclicks)
        {
            clickScript.clicksPerSecond += upgrade.upgradePower;
        }

        else
        {
            clickScript.clicksPerClick += upgrade.upgradePower;
        }

    }
}