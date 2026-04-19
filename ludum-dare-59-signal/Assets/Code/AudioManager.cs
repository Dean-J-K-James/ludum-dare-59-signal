/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AudioManager : Singleton<AudioManager>   // ← Fixed: was SignalManager
{
    [SerializeField] private TextMeshProUGUI[] consoleLines;   // Array of 5 (or more) text lines

    private List<string> consoleItems = new List<string>();


    public void Play(AudioClip clip, Transform transform)
    {

    }
}