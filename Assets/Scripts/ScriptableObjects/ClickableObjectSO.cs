using System;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "ClickableObjectSO", menuName = "Scriptable Objects/ClickableObjectSO")]
public class ClickableObjectSO : ScriptableObject
{
    public Image backgroundImage;
    public Image clickableObjectImage;   
}
