/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class TurnCooldown : MonoBehaviour
{
    public float cooldown; //
    public float actualCooldown; //
    public float timer; //

    /**
     * 
     */
    void Update()
    {
        timer += Time.deltaTime;

        actualCooldown = cooldown;

        var x = GetComponent<Unit>().x;
        var y = GetComponent<Unit>().y;

        var tile = Utility.GetGameObjectAt(x, y, "Tile");

        if (tile != null)
        {
            actualCooldown += tile.GetComponent<Tile>().turnCooldown;
        }

        if (timer >= actualCooldown)
        {
            var turnComponents = GetComponents<ITurn>();

            foreach (var turnComponent in turnComponents)
            {
                if(turnComponent.OnTurn())
                {
                    timer = 0;
                    break;
                }
            }
        }
    }
}
