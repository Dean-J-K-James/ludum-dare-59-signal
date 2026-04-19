/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;
using UnityEngine.UI;

/**
 * 
 */
public class Health : MonoBehaviour
{
    public int health; //
    public int maxHealth; //

    void Start()
    {
        ChangeHealth(0);
    }

    /**
     * 
     */
    void ChangeHealth(int amount)
    {
        health = Mathf.Clamp(health + amount, 0, maxHealth);

        SendMessage("OnHealthChanged", SendMessageOptions.DontRequireReceiver);

        if (health <= 0)
        {
            SendMessage("OnDeath", SendMessageOptions.DontRequireReceiver);
            //Destroy(gameObject);
        }
    }
}
