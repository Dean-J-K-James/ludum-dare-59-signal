/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class Resource : MonoBehaviour
{
    public int amount; //

    void OnDeath()
    {
        ResourceManager.I.AddResources(amount);
        //Statistics.I.SetValue($"{amount}");
    }
}
