using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SoundFollower : MonoBehaviour
{
    GameObject objectToFollow;
    [SerializeField] TilemapCollider2D tileCollider;
    [SerializeField] Collider2D otherCollider;
    StudioEventEmitter _sound;

    private void Awake() {
        objectToFollow = GameObject.FindWithTag("Player");
        _sound = GetComponent<StudioEventEmitter>();
    }

    void FixedUpdate()
    {
        if (!_sound.IsPlaying()) {
            _sound.Play();
        }
        Vector2 positionTarget = Vector2.MoveTowards(transform.position, objectToFollow.transform.position, 100);
        if (tileCollider != null) {
            GetComponent<Rigidbody2D>().MovePosition(tileCollider.ClosestPoint(positionTarget));
        }
        else if (otherCollider != null) {
            GetComponent<Rigidbody2D>().MovePosition(otherCollider.ClosestPoint(positionTarget));
        }

    }
}
