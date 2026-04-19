/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class BatteryPack : MonoBehaviour
{
    public int charge; //

    /**
     * 
     */
    void OnPlayerPickedUp(Player player)
    {
        SignalManager.I.AddSignal(charge);
        Destroy(gameObject);
    }
}
