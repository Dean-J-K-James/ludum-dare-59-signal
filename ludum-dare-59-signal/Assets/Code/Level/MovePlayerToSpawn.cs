///**********************************************/
///* Dean James * Unity Project * Ludum Dare 59 */
///**********************************************/

//using UnityEngine;

///**
// * 
// */
//public class MovePlayerToSpawn : MonoBehaviour
//{
//    /**
//     * 
//     */
//    void Start()
//    {
//        var spawns = FindObjectsByType<Door>();

//        foreach (var spawn in spawns)
//        {
//            if (spawn.level == LevelData.I.prevLevel)
//            {
//                var player = FindAnyObjectByType<Player>().GetComponent<Unit>();
//                player.x = Mathf.RoundToInt(spawn.transform.position.x);
//                player.y = Mathf.RoundToInt(spawn.transform.position.y);
//                player.transform.position = spawn.transform.position;
//                break;
//            }
//        }
//    }
//}
