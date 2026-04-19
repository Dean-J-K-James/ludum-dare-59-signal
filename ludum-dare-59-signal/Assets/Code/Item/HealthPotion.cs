/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class HealthPotion : MonoBehaviour
{
    public int health; //

    /**
     * 
     */
    void OnPlayerPickedUp(Player player)
    {
        if (player.GetComponent<Health>().health < player.GetComponent<Health>().maxHealth)
        {
            player.SendMessage("ChangeHealth", health, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }
}
