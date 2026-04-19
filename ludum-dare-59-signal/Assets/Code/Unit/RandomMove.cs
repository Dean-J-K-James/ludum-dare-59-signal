/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class RandomMove : MonoBehaviour, ITurn
{
    /**
     * 
     */
    public bool OnTurn()
    {
        int x = GetComponent<Unit>().x;
        int y = GetComponent<Unit>().y;

        switch (Random.Range(0, 4))
        {
            case 0: y++; break;
            case 1: x--; break;
            case 2: y--; break;
            case 3: x++; break;
            default:
                break;
        }

        if (Utility.IsWalkable(x, y))
        {
            GetComponent<Unit>().x = x;
            GetComponent<Unit>().y = y;
            return true;
        }

        return false;
    }
}
