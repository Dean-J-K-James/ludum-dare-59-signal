/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class PlayerSignal : MonoBehaviour
{
    /**
     * 
     */
    void ChangeHealth(int amount)
    {
        SignalManager.I.AddSignal(amount);
    }
}
