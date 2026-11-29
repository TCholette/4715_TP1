using UnityEngine;

public class GliderPickup : MonoBehaviour
{
    [SerializeField] private GliderSelector _selector;
    [SerializeField] private int _index;
    [SerializeField] private int _prev;
    [SerializeField] private int _next;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _selector.GainGlider(_index, _prev, _next);
            Destroy(this.gameObject);
        }
    }
}
