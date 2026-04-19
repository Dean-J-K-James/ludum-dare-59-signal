/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/**
 * 
 */
public class PressAnyKeyToContinue : MonoBehaviour
{
    public string sceneToLoad; //
    private bool loading = false; //

    /**
     * 
     */
    void Update() { if (loading == false && Keyboard.current.anyKey.wasPressedThisFrame) { loading = true; StartCoroutine(LoadLevelCoroutine()); } }


    IEnumerator LoadLevelCoroutine()
    {
        yield return SceneTransition.I.FadeRoutine(0f, 1f);
        yield return SceneManager.LoadSceneAsync(sceneToLoad);
    }
}
