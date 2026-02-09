using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositioningObject : MonoBehaviour
{
    public GameObject posObject;
    private GameObject materialManager;
    
    void Start()
    {
        materialManager = GameObject.Find("MaterialManager");

        DeleteAllChildren();
        InstantiatePosObject();
    }

    public void ChangePositionedObject(GameObject obj)
    {
        posObject = obj;

        DeleteAllChildren();
        InstantiatePosObject();
    }

    void InstantiatePosObject()
    {
        var newPosObject = Instantiate(posObject);
        newPosObject.transform.parent = gameObject.transform;
        newPosObject.transform.localPosition = new Vector3(0, 0, 0);

        materialManager.GetComponent<MaterialManager>().SetObject(newPosObject);
    }

    void DeleteAllChildren()
    {
        foreach(Transform child in transform)
        {
            GameObject.Destroy(child.gameObject);
        }   
    }
}
