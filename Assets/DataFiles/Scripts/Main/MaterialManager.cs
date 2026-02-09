using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MaterialManager : MonoBehaviour
{
    public GameObject obj;
    public Color color;
    public Material material;
    public PartsManager partsManager;
    public GameObject selectedPart;
    public GameObject[] parts;

    public void SetObject(GameObject obj)
    {
        this.obj = obj;

        SeparateChildren();
    }

    public void SeparateChildren()
    {
        var children = obj.GetComponentsInChildren<Transform>();
        
        parts = new GameObject[children.Length - 1];

        for(int i = 0; i < children.Length - 1; i++)
        {
            parts[i] = children[i + 1].gameObject;
        }

        selectedPart = parts[0];

        ShowParts();
    }

    public void SelectPart(GameObject newSelectedPart)
    {
        selectedPart = newSelectedPart;
    }

    public void SetColor(Color clr)
    {
        color = clr;
        selectedPart.GetComponent<MeshRenderer>().material.SetColor("_Color", color);
    }
    public void SetMaterial(Material newMaterial)
    {
        selectedPart.GetComponent<MeshRenderer>().material = newMaterial;
        selectedPart.GetComponent<MeshRenderer>().material.SetColor("_Color", color);
    }
    
    public void ShowParts()
    {
        partsManager.ShowParts(parts);
    }
}
