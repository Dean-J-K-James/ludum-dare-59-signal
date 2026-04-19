/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/**
 * 
 */
public class LevelManager : Singleton<LevelManager>
{
    Coroutine loadLevelCoroutine; //
    public string currentLevel; //
    public int numberOfLevels; //
    int levelIndex = 0; //

    /**
     * 
     */
    void Start()
    {
        LevelManager.I.LoadLevel();
        ConsoleManager.I.Log("Welcome back!");
        ConsoleManager.I.Log("Try collect as many diamonds as you can.");
        ConsoleManager.I.Log("Be quick though, your drone, SIGNA-L will be out of range soon.");
    }

    /**
     * 
     */
    public void LoadLevel()
    {

        if (loadLevelCoroutine != null)
        {
            StopCoroutine(loadLevelCoroutine);
        }

        string level = "scn-level-" + levelIndex;
        levelIndex++;

        if (levelIndex >= numberOfLevels)
        {
            levelIndex = 0;
        }

        Debug.Log("Loading level: " + level);

        loadLevelCoroutine = StartCoroutine(LoadLevelCoroutine(level));

    }

    IEnumerator LoadLevelCoroutine(string level)
    {
        if (currentLevel != "")
        {
            Debug.Log("Unloading level: " + currentLevel);
            yield return SceneTransition.I.FadeRoutine(0f, 1f);
            yield return SceneManager.UnloadSceneAsync(currentLevel);
        }

        yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);

        currentLevel = level;

        Player.I.GetComponent<Unit>().x = 0;
        Player.I.GetComponent<Unit>().y = 0;
        Player.I.transform.position = Vector2.zero;

        yield return SceneTransition.I.FadeRoutine(1f, 0f);
    }
}
