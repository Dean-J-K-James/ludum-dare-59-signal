/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class CombatIfPlayerNear : MonoBehaviour, ITurn
{
    public AudioClip clip; //
    public string unitName; //
    public int damage; //

    /**
     * 
     */
    public bool OnTurn()
    {
        int x = GetComponent<Unit>().x;
        int y = GetComponent<Unit>().y;

        if (Player.I == null)
            return false;

        int px = Player.I.GetComponent<Unit>().x;
        int py = Player.I.GetComponent<Unit>().y;

        if (Vector2.Distance(new Vector2Int(x, y), new Vector2Int(px, py)) < 1.8f)
        {
            Player.I.SendMessage("ChangeHealth", -damage, SendMessageOptions.DontRequireReceiver);
            ConsoleManager.I.Log(unitName + " hit you for <color=\"red\">" + damage + "</color> damage!");
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 1f);
            return true;
        }

        return false;
    }
}
