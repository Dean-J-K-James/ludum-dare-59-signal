/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using TMPro;
using UnityEngine;

/**
 * 
 */
public class Statistics : Singleton<Statistics>
{
    [SerializeField] TextMeshProUGUI txtSignal;    //
    [SerializeField] TextMeshProUGUI txtResources; //

    /**
     * 
     */
    public void SetSignal(string m) { txtSignal.SetText(m); }
    public void SetResources(string m) { txtResources.SetText(m); }
}
