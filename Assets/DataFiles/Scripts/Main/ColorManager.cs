using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorManager : MonoBehaviour
{
    [SerializeField]
    private MaterialManager materialManager;
    [SerializeField]
    private GameObject colorsContent;

    [SerializeField]
    private GameObject sampleColorButton;

    [SerializeField]
    private Color[] colors;

    void Start()
    {
        InstantiateColorButtons();
    }

    private void InstantiateColorButtons()
    {
        foreach(Color clr in colors)
        {
            GameObject obj = GameObject.Instantiate(sampleColorButton);

            obj.transform.parent = colorsContent.transform;

            Image image = obj.GetComponent<Image>();
            ColorChanger colorChanger = obj.GetComponent<ColorChanger>();

            image.color = clr;
            colorChanger.color = clr;
            colorChanger.materialManager = materialManager;
        }
    }
}
