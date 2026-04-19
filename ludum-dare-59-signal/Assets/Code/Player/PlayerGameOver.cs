///**********************************************/
///* Dean James * Unity Project * Ludum Dare 59 */
///**********************************************/

//using System.Collections;
//using UnityEngine;
//using UnityEngine.SceneManagement;

///**
// * 
// */
//public class PlayerGameOver : MonoBehaviour
//{
//    /**
//     * 
//     */
//    void OnDeath()
//    {
//        StartCoroutine(LoadLevelCoroutine());
//    }

//    IEnumerator LoadLevelCoroutine()
//    {
//        yield return SceneTransition.I.FadeRoutine(0f, 1f);
//        yield return SceneManager.LoadSceneAsync("scn-game-over");
//    }
//}
