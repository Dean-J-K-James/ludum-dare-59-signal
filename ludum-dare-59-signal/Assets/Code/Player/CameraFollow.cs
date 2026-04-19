/**********************************************/
/* Dean James * Unity Project * Ludum Dare 59 */
/**********************************************/

using UnityEngine;

/**
 * 
 */
public class CameraFollow : MonoBehaviour
{
    /**
     * 
     */
    void Update()
    {
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, Camera.main.transform.position.z);
    }
}
