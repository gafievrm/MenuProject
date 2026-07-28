using UnityEngine;

[CreateAssetMenu(fileName = "New object", menuName = "Objects/Object")]
public class Object : ScriptableObject
{
    public GameObject objectPrefab;
    public Sprite objectSprite;
    public string objectName;
    public bool isPlayer;
}
