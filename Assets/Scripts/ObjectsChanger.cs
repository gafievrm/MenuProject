using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectsChanger : MonoBehaviour
{
    public Transform playerHolder;
    public Image foundationHolder;
    public Animator animator;

    public float jumpTime;

    public void InstantiateObject(Object newObject)
    {
        bool _isPlayer = newObject.isPlayer;

        if (_isPlayer)
        {
            if (playerHolder.childCount > 0)
                Destroy(playerHolder.GetChild(0).gameObject);
            GameObject temp = Instantiate(newObject.objectPrefab, playerHolder.position, Quaternion.identity, playerHolder);
            StartCoroutine(AnimatePlayer(temp));
        }
        else
        {
            foundationHolder.sprite = newObject.objectSprite;
        }
    }

    IEnumerator AnimatePlayer(GameObject temp)
    {
        animator.Play("Animation_jump");

        yield return new WaitForSeconds(jumpTime);

        temp.GetComponent<Animator>().SetBool("Idle", true);
    }
}
