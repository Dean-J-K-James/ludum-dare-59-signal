/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class DestroyOnDeath : MonoBehaviour
{
    /**
     * 
     */
    void OnDeath()
    {
        Destroy(gameObject);
    }
}
