/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;
using UnityEngine.InputSystem;

/**
 * 
 */
public class PlayerMoveKeyboard : MonoBehaviour, ITurn
{
    /**
     * 
     */
    public bool OnTurn()
    {
        int x = GetComponent<Unit>().x;
        int y = GetComponent<Unit>().y;

        if (Keyboard.current.wKey.isPressed) y++;
        if (Keyboard.current.aKey.isPressed) x--;
        if (Keyboard.current.sKey.isPressed) y--;
        if (Keyboard.current.dKey.isPressed) x++;

        if (x != GetComponent<Unit>().x || y != GetComponent<Unit>().y)
        {
            Debug.Log("Attempting to move player: " + Utility.IsWalkable(x, y));
            if (Utility.IsWalkable(x, y))
            {
                GetComponent<Unit>().x = x;
                GetComponent<Unit>().y = y;

                SendMessage("OnTileChanged", SendMessageOptions.DontRequireReceiver);
                return true;
            }
        }

        return false;
    }

}
