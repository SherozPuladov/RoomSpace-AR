using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    public Color color;
    public MaterialManager materialManager;
    
    public void ApplyColor()
    {
        materialManager.SetColor(color);
    }
}
