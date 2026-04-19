/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class PlayerPickupItem : MonoBehaviour
{
    /**
     * 
     */
    void OnTileChanged()
    {
        int x = GetComponent<Unit>().x;
        int y = GetComponent<Unit>().y;

        var item = Utility.GetGameObjectAt(x, y, "Item");

        Debug.Log(item);

        if (item != null)
        {
            item.SendMessage("OnPlayerPickedUp", GetComponent<Player>(), SendMessageOptions.DontRequireReceiver);
        }
    }
}
