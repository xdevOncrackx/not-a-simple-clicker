using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Upgrade", menuName = "Scriptable Objects/UpgradeSO")]
public class UpgradeSO : ScriptableObject
{
    
    public string priceText;
    public Sprite itemIcon;
    public double upgradePower;
    public bool isUpgradingAutoclicks = false;
    
}
 