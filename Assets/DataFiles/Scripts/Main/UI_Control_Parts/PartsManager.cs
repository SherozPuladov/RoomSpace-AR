using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartsManager : MonoBehaviour
{
    [SerializeField]
    private MaterialManager materialManager;

    [SerializeField]
    private GameObject partsContent;

    [SerializeField]
    private GameObject samplePartButton;

    [SerializeField]
    private GameObject[] partButtons;

    [SerializeField]
    private Text[] texts;

    public void ShowParts(GameObject[] newParts)
    {
        DeleteOldParts();

        partButtons = new GameObject[newParts.Length];
        texts = new Text[newParts.Length];

        for(int i = 0; i < newParts.Length; i++)
        {
            partButtons[i] = GameObject.Instantiate(samplePartButton);
            
            partButtons[i].transform.parent = partsContent.transform;
            partButtons[i].SetActive(true);
            SelectAPart sap = partButtons[i].GetComponent<SelectAPart>();
            sap.GetType().GetField("part").SetValue(sap, newParts[i]);

            Text[] textInChilds = partButtons[i].GetComponentsInChildren<Text>();
            texts[i] = textInChilds[0];

            texts[i].text = newParts[i].name;
        }
    }

    private void DeleteOldParts()
    {
        foreach(GameObject partBtn in partButtons)
        {
            Destroy(partBtn);
        }
    }
}
