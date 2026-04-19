/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class ResourceManager : Singleton<ResourceManager>
{
    [SerializeField] int resources; //

    void Start()
    {
        PersistentData.resources = 0;
    }

    public void AddResources(int amount)
    {
        resources += amount;
        PersistentData.resources = resources;
        Statistics.I.SetResources($"{Mathf.RoundToInt(resources)}");
    }
}
