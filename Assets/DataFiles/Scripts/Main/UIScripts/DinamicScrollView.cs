using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DinamicScrollView : MonoBehaviour
{
    [SerializeField]
    private Transform scrollViewContent;

    [SerializeField]
    private List<GameObject> prefabs;

    private void Start() {
        DeleteAllChildren();
        InstantiatePrefabs();
    }

    private void ChangePrefabs()
    {

    }

    private void InstantiatePrefabs()
    {
        GameObject instant;
        foreach(GameObject obj in prefabs)
        {
            instant = Instantiate(obj);
            instant.transform.parent = gameObject.transform;
        }
    }

    private void DeleteAllChildren()
    {
        foreach(Transform child in transform)
        {
            GameObject.Destroy(child.gameObject);
        }   
    }
}
