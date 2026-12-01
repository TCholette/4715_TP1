using FMODUnity;
using UnityEngine;

public class RobotSaveZone : MonoBehaviour
{

    [SerializeField] private StudioEventEmitter _sound;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.GetComponent<RobotRescueHandler>() != null)
        {
            collision.gameObject.GetComponent<RobotRescueHandler>().GainRobots();
        }
    }
}
