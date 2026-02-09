using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RotateObject : MonoBehaviour
{
    public GameObject objectToRotate;
    [SerializeField] private float rotationSpeed = 10f;
    private bool isRotating = false;

    void Update()
    {
        if(isRotating)
        {
            objectToRotate.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }

    public void RotateObj()
    {
        isRotating = !isRotating;
    }
}
