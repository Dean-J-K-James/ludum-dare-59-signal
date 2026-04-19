/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class UnitInterpolatePosition : MonoBehaviour
{
    public float speed; //

    /**
     * 
     */
    void Update()
    {
        int x = GetComponent<Unit>().x;
        int y = GetComponent<Unit>().y;

        if (Vector2.Distance(new Vector2(x, y), transform.position) >= 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(x, y), speed * Time.deltaTime);
        }
        else
        {
            transform.position = new Vector2(x, y);
        }
    }
}
