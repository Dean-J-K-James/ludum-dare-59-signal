/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;
using UnityEngine.UI;

/**
 * 
 */
public class HealthUI : MonoBehaviour
{
    public GameObject healthParent; //
    public Image healthBar; //
    public Health health; //

    /**
     * 
     */
    void OnHealthChanged()
    {
        healthParent.SetActive(health.health < health.maxHealth);
        healthBar.fillAmount = (float)health.health / health.maxHealth;
    }
}
