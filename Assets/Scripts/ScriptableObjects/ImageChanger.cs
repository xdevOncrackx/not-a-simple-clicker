using UnityEngine;
using UnityEngine.UI;

public class ImageChanger : MonoBehaviour
{
    [SerializeField] Sprite[] backgrounds;
    [SerializeField] Sprite[] clickables;
    [SerializeField] Button clickableButton;
    [SerializeField] Image image;
    public void NextImage()
    {
        image.sprite = backgrounds[Random.Range(0, backgrounds.Length)];
        clickableButton.GetComponent<Image>().sprite = clickables[Random.Range(0, clickables.Length)];
    }
}
