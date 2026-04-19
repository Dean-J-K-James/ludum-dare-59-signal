/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/**
 * 
 */
public class GameOver : MonoBehaviour
{
    public TextMeshProUGUI txtGameOver; //
    /**
     * 
     */
    void Start()
    {
        txtGameOver.text = $"You Collected {PersistentData.resources} Resources";
    }
}
