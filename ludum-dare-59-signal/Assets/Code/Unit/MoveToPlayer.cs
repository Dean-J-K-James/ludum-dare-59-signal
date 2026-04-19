/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class MoveToPlayer : MonoBehaviour, ITurn
{
    /**
     * 
     */
    public bool OnTurn()
    {
        int x = GetComponent<Unit>().x;
        int y = GetComponent<Unit>().y;

        int px = Player.I.GetComponent<Unit>().x;
        int py = Player.I.GetComponent<Unit>().y;

        //Look at all neighbouring tiles.
        //If it is not walkable, skip.
        //Calculate distance from that tile to the player.
        //The tile with the lowest distance is where we move.

        int cx = x;
        int cy = y;
        var cdistance = 100f;

        for (int i = x - 1; i <= x + 1; i++)
        {
            for (int j = y - 1; j <= y + 1; j++)
            {
                if(i == x && j == y)
                    continue;

                if(Utility.IsWalkable(i, j) == false)
                    continue;

                var distance = Vector2.Distance(new Vector2(i, j), new Vector2(px, py));

                if(distance < cdistance)
                {
                    cx = i;
                    cy = j;
                    cdistance = distance;
                }
            }
        }

        if (cx != x || cy != y)
        {
            GetComponent<Unit>().x = cx;
            GetComponent<Unit>().y = cy;

            return true;
        }

        return false;
    }
}
