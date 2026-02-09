using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectAPart : MonoBehaviour
{
    [SerializeField]
    private MaterialManager materialManager;
    public GameObject part;
    
    public void SelectPart()
    {
        materialManager.SelectPart(part);
    }
}
