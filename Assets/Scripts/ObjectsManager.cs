using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectsManager : MonoBehaviour
{
    public List<Object> players, foundations;
    public List<ObjectTile> playerTiles, foundationTiles;

    public TMP_Text itemName;
    public Button selectButton;

    public ObjectsChanger changer;
    public Groups groups;

    Object currentPlayer, currentFoundation;
    ObjectTile selectedPlayerTile, selectedFoundationTile, currentPlayerTile, currentFoundationTile;

    void Start()
    {
        if (currentPlayer == null)
        {
            SelectObject(playerTiles[0]);
            Apply(0);
        }
        if (currentFoundation == null)
        {
            SelectObject(foundationTiles[0]);
            Apply(1);
        }
    }

    public void AddTiles(List<ObjectTile> tilesList, ObjectTile newObject)
    {
        if (tilesList == null)
            tilesList = new List<ObjectTile>();

        tilesList.Add(newObject);
    }

    public void Apply(int _currentGroup = -1)
    {
        if (_currentGroup < 0)
            _currentGroup = groups.currentGroupIndex;
        ref ObjectTile selectedTile = ref (_currentGroup == 0 ? ref selectedPlayerTile : ref selectedFoundationTile);
        ref ObjectTile currentTile = ref (_currentGroup == 0 ? ref currentPlayerTile : ref currentFoundationTile);

        if (currentTile != null && selectedTile != currentTile)
        {
            if (selectedTile != null)
            { 
                PlayerPrefs.SetInt(selectedTile.objectData.name, 0);
                selectedTile.UpdateUIStatus(ObjectTile.Status.None);
            }

            selectedTile = currentTile;
            selectedTile.UpdateUIStatus(ObjectTile.Status.Selected);
            selectButton.interactable = false;

            PlayerPrefs.SetInt(selectedTile.objectData.name, 1);
        }
    }

    public void SelectObject(ObjectTile tile)
    {
        bool _isPlayer = tile.objectData.isPlayer;
        ref Object currentObject = ref (_isPlayer ? ref currentPlayer : ref currentFoundation);
        ref ObjectTile currentObjectTile = ref (_isPlayer ? ref currentPlayerTile : ref currentFoundationTile);
        ref ObjectTile selectedObjectTile = ref (_isPlayer ? ref selectedPlayerTile : ref selectedFoundationTile);

        if (tile != selectedObjectTile)
            selectButton.interactable = true;
        else
            selectButton.interactable = false;

        if (tile.objectData.name != "" && tile != currentPlayerTile)
        {
            currentObject = tile.objectData;
            if (currentObjectTile != null)
                currentObjectTile.highlightFrame.enabled = false;
            currentObjectTile = tile;

            itemName.text = tile.objectData.objectName;
            changer.InstantiateObject(tile.objectData);
        }
    }
}
