/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;
using UnityEngine.InputSystem;

/**
 * 
 */
public class PlayerCombat : MonoBehaviour, ITurn
{
    public AudioClip clip; //
    public int damage; //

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
            var unit = Utility.GetGameObjectAt(x, y, "Unit");

            if (unit != null)
            {
                unit.SendMessage("ChangeHealth", -damage, SendMessageOptions.DontRequireReceiver);
                AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 1f);

                return true;
            }
        }

        return false;
    }

}
