/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class PlayerInteract : MonoBehaviour
{
    public Tile tile; //

    /**
     * 
     */
    void OnTileChanged()
    {
        int x = GetComponent<Unit>().x;
        int y = GetComponent<Unit>().y;

        tile = Utility.GetGameObjectAt(x, y, "Tile").GetComponent<Tile>();

        if (tile != null)
        {
            tile.SendMessage("OnPlayerEnter", GetComponent<Player>(), SendMessageOptions.DontRequireReceiver);
        }
    }

    void Update()
    {
        if (tile != null)
        {
            tile.SendMessage("OnPlayerOver", GetComponent<Player>(), SendMessageOptions.DontRequireReceiver);
        }
    }
}
