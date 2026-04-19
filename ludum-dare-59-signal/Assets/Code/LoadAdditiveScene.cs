/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;
using UnityEngine.SceneManagement;

/**
 * 
 */
public class LoadAdditiveScene : MonoBehaviour
{
    public string scene; //

    /**
     * 
     */
    void Awake() { SceneManager.LoadScene(scene, LoadSceneMode.Additive); }
}
