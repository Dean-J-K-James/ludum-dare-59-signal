/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/**
 * 
 */
public class SignalManager : Singleton<SignalManager>
{
    [SerializeField] float signal; //
    [SerializeField] float drainSpeed; //
    [SerializeField] VolumeProfile volumeProfile;
    [SerializeField] FilmGrain filmGrain; //
    bool gameover = false; //

    void Start()
    {
        volumeProfile.TryGet(out filmGrain);
    }

    /**
     * 
     */
    void Update()
    {
        signal -= drainSpeed * Time.deltaTime;
        Statistics.I.SetSignal($"{Mathf.RoundToInt(signal)}%");

        if (filmGrain != null)
        {
            //float n = (100f - signal) / 100f;
            //float t = n * 0.25f;

            //Debug.Log("Setting film grain intensity to: " + t);

            //filmGrain.intensity.Override(t);
        }

        if (gameover == false && signal <= 0)
        {
            gameover = true;
            StartCoroutine(LoadLevelCoroutine());
        }
    }

    public void AddSignal(int charge)
    {
        signal = Mathf.Min(signal + charge, 100);
        Statistics.I.SetSignal($"{Mathf.RoundToInt(signal)}%");
    }

    IEnumerator LoadLevelCoroutine()
    {
        yield return SceneTransition.I.FadeRoutine(0f, 1f);
        yield return SceneManager.LoadSceneAsync("scn-game-over");
    }
}
