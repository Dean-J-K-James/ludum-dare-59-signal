/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using Unity.VisualScripting;
using UnityEngine;

/**
 * 
 */
public class Lava : MonoBehaviour
{
    public AudioClip clip; //
    public int damage; //
    public float cooldown; //
    public float timer; //

    /**
     * 
     */
    void OnPlayerEnter(Player player)
    {
        timer = 0;
    }

    /**
     * 
     */
    void OnPlayerOver(Player player)
    {
        timer += Time.deltaTime;

        if (timer >= cooldown)
        {
            timer = 0;
            player.SendMessage("ChangeHealth", -damage, SendMessageOptions.DontRequireReceiver);
            ConsoleManager.I.Log("You burned in lava for <color=\"red\">" + damage + "</color> damage!");
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 1f);
        }
    }
}
