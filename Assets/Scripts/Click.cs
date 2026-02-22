using System;
using System.Numerics;
using TMPro;
using UnityEngine;

public class Click : MonoBehaviour
{
    public double clicksPerSecond = 0;
    public float timer = 0f;

    private float autoClickTimer = 1f;

    [SerializeField] private TMP_Text clickCounterText;
    [SerializeField] private ImageChanger backgrounds;

    public double ClickCounter = 0;
    public double clicksPerClick = 1;

    public void ForClick()
    {
        ClickCounter += clicksPerClick;
        UpdateUI();
        backgrounds.NextImage();
    }

    private string[] Values = new string[]
    {
        "", "Thousand", "Million", "Billion", "Trillion", "Quadrillion", "Quintillion", "Sextillion", "Septillion",
        "Octillion", "Nonillion", "Decillion", "Undecillion", "DuoDecillion", "Tredecillion", "QuattuorDecillion",
        "QuinDecillion", "SexDecillion", "OctoDecillion", "NovemDecillion", "TreQuadrillion", "SexQuadrillion",
        "OctoQuadrillion", "DuoQuadrillion",
    };
    public void UpdateUI()
    {
        double buffet = ClickCounter;
        int count = 0;
        while (buffet > 1000 && count < Values.Length -1)
        {
            buffet /= 1000;
            count++;
        }
        clickCounterText.text = buffet.ToString()+Values[count];
    }
    private void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        if (timer < autoClickTimer) 
        {
            
            return;
        }
        timer = 0f;
        
       ClickCounter += clicksPerSecond;
       UpdateUI();
        
    }
}

