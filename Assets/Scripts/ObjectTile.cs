using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ObjectTile : MonoBehaviour, IPointerClickHandler
{
    public enum Status
    {
        None,
        Selected,
        Locked
    }

    public Sprite selected, locked;
    public Status objectStatus, previousStatus;
    public Image statusImage, highlightFrame, imageHolder;
    public Object objectData;

    public int groupIndex;

    ObjectsManager objectsManager;

    public void UpdateUIStatus(Status status)
    {
        previousStatus = objectStatus;

        switch (status)
        {
            case Status.None:
                statusImage.enabled = false;
                break;
            case Status.Selected:
                statusImage.enabled = true;
                statusImage.sprite = selected;
                break;
            case Status.Locked:
                statusImage.enabled = true;
                statusImage.sprite = locked;
                break;
            default:
                break;
        }

        objectStatus = status;
    }

    void LoadData()
    {
        Status selectedData = (Status)PlayerPrefs.GetInt(objectData.name, 0);

        if (selectedData == Status.Selected)
        {
            Select();
            objectsManager.Apply(groupIndex);
        }

    }

    void Start()
    {
        objectsManager = FindObjectOfType<ObjectsManager>();
        objectsManager.AddTiles(objectData.isPlayer ? objectsManager.playerTiles : objectsManager.foundationTiles, this);

        imageHolder.sprite = objectData.objectSprite;

        highlightFrame.enabled = false;

        LoadData();

        UpdateUIStatus((Status)PlayerPrefs.GetInt(objectData.name, 0));
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Select();
    }

    void Select()
    {
        objectsManager.SelectObject(this);
        highlightFrame.enabled = true;
    }
}
