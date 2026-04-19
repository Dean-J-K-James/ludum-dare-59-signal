/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class Door : MonoBehaviour
{
    public string level; //
    //public string position; //
    //public Spawn spawn; //

    /**
     * 
     */
    void OnPlayerEnter(Player player)
    {
        if (level != "")
        {
            //LevelData.I.prevLevel = LevelData.I.nextLevel;
            //LevelData.I.nextLevel = level;

            LevelManager.I.LoadLevel();
        }
    }
}
