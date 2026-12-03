using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ZoneTriggerEnd : MonoBehaviour
{
    public static Action<GameObject> EndTrigger;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            EndTrigger?.Invoke(other.gameObject);
        }
    }

#if UNITY_EDITOR
    public GameObject da;
    public bool presse = false;
    private void Update()
    {
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            presse = true;
            da.transform.position = this.gameObject.transform.position;
            //if (da.CompareTag("Player"))
            //{
            //    EndTrigger?.Invoke(da);
            //}
        }
    }
#endif
}
