using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField]
    private Transform mainMenu;
    
    [SerializeField]
    private GameObject turnBackButton;

    [SerializeField]
    private GameObject exitButton;

    [SerializeField]
    private GameObject infoButton;

    [SerializeField]
    private ScrollRect scrollRect;

    void Start()
    {
        ChangeMenu(mainMenu);
    }

    public void ChangeMenu(Transform selectedMenu)
    {
        foreach(Transform child in transform)
        {
            if(child == selectedMenu)
            {
                child.gameObject.SetActive(true);
                if(selectedMenu == mainMenu)
                {
                    turnBackButton.SetActive(false);
                    exitButton.SetActive(true);
                    infoButton.SetActive(true);
                }
                else
                {
                    turnBackButton.SetActive(true);
                    exitButton.SetActive(false);
                    infoButton.SetActive(false);
                }
            }
            else
            {
                child.gameObject.SetActive(false);
            }
        }  

        scrollRect.content = (RectTransform)selectedMenu;
    }
}
