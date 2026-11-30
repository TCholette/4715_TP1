using UnityEngine;

public class ZoneDarkness : MonoBehaviour
{
    [SerializeField] private float alpha;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            UiFader.Instance.SetBaseAlpha(alpha, true);
        }
    }
}
