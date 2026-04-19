/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/**
 * 
 */
public class SceneTransition : MonoBehaviour
{
    public Image fadeImage; //
    public float fadeDuration; //

    public static SceneTransition I; //

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        I = this;
    }

    public IEnumerator FadeRoutine(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        Color color = fadeImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = color;
            yield return null;
        }

        color.a = endAlpha;
        fadeImage.color = color;
    }
}
