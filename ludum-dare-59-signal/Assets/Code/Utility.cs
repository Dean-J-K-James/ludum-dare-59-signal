/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public static class Utility
{

    /**
     * 
     */
    public static bool IsWalkable(int x, int y)
    {
        var tile = GetGameObjectAt(x, y, "Tile");
        var unit = GetGameObjectAt(x, y, "Unit");

        //Debug.Log(tile);
        //Debug.Log(unit);

        if (tile == null)
            return false;

        if (unit != null)
            return false;

        return tile.GetComponent<Tile>().walkable;
    }


    public static GameObject GetGameObjectAt(int x, int y, string mask)
    {
        int layer = LayerMask.GetMask(mask);
        var obj = Physics2D.OverlapPoint(new Vector2(x, y), layer);

        return obj != null ? obj.gameObject : null;
    }
}
