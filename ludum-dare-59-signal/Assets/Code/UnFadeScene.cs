/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections;
using UnityEngine;

/**
 * 
 */
public class UnFadeScene : MonoBehaviour
{
    /**
     * 
     */
    IEnumerator Start()
    {
        yield return SceneTransition.I.FadeRoutine(1f, 0f);
    }
}
