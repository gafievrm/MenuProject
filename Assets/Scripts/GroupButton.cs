using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GroupButton : MonoBehaviour, IPointerClickHandler
{
    public Image image;
    Groups groups;

    public void OnPointerClick(PointerEventData eventData)
    {
        groups.ClickButton(this);
    }

    private void Awake()
    {
        image = GetComponent<Image>();
        groups = FindObjectOfType<Groups>();
    }
}
