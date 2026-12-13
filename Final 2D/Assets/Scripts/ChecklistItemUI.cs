using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;

    public GameObject _requiredItem;

    // ------------------------------------------------------------------------
    public void SetItem(GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.
        _requiredItem = itemObject;
        // Change our item sprite to the itemObject's SpriteRenderer's sprite.
        ///_requiredItem._spriteRenderer = _itemImage;
        /// _requiredItem = itemObject.GetComponent<SpriteRenderer>();
    }
    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        // Change our checkbox sprite to the filled checkbox version.
        if (_requiredItem.gameObject == false || _requiredItem.gameObject.tag.Equals("Kick")) 
        {
            Debug.Log("checked");
            Instantiate(_filledCheckSprite, gameObject.transform.position, Quaternion.identity);
            transform.GetChild(0).gameObject.SetActive(true);


        }
    }

}