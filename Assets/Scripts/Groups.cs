using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Groups : MonoBehaviour
{
    public List<GroupButton> buttons;
    public List<GameObject> groups;

    public int currentGroupIndex;

    public Color selected, unselected;

    GroupButton selectedGroup;

    private void Awake()
    {
        IndexTiles();
    }

    private void Start()
    {
        ClickButton(buttons[PlayerPrefs.GetInt("SelectedGroup", 0)]);
    }

    void IndexTiles()
    {
        for (int i = 0; i < groups.Count; i++)
        {
            foreach (var item in groups[i].GetComponentsInChildren<ObjectTile>())
            {
                item.groupIndex = i;
            }
        }
    }

    int GroupIndex(GroupButton button)
    {
        return button.transform.GetSiblingIndex();    
    }

    void ClearGroups()
    {
        foreach (var item in groups)
        {
            item.SetActive(false);
        }
    }

    void ResetButton()
    {
        foreach (var item in buttons)
        {
            item.image.color = unselected;
        }
    }

    public void ClickButton(GroupButton groupButton)
    {
        if (selectedGroup != groupButton)
        {
            ResetButton();
            selectedGroup = groupButton;
            groupButton.image.color = selected;
            PlayerPrefs.SetInt("SelectedGroup", GroupIndex(groupButton));
            ClearGroups();
            currentGroupIndex = GroupIndex(groupButton);
            groups[GroupIndex(groupButton)].SetActive(true);
        }
    }
}
