using System;
using UnityEngine;

public class UpgradeList : MonoBehaviour
{
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform contentParent;
    [SerializeField] private int slotsCount;
    [SerializeField] private Click clickScript;
    
    // ReSharper disable InconsistentNaming
    [SerializeField] private UpgradeSO[] itemsData;
    private InvSlotDisplay[] itemDisplayers;

    private void Start()
    {
        slotsCount = itemsData.Length;
        itemDisplayers = new InvSlotDisplay[slotsCount];
        for (int i = 0; i < slotsCount; i++)
        {
            InvSlotDisplay display = Instantiate(slotPrefab, contentParent).GetComponent<InvSlotDisplay>();
            display.CreateUpgrade(itemsData[i]);
            display.clickScript = clickScript;
        }
    }
}
