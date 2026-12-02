using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ZoneDarkness : MonoBehaviour
{
    [SerializeField] private float alpha;
    private Light2D _light;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _light = collision.GetComponent<PlatformerCharacter2D>().m_Light;
            UiFader.Instance.SetBaseAlpha(alpha, true);
            _light.intensity = alpha;
        }
    }
}
