using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TVZone : MonoBehaviour
{
    [SerializeField] private TelevisionText televisionText;
    [SerializeField] private List<string> baseTexts;
    [SerializeField] private List<string> enterTexts;
    [SerializeField] private List<string> exitTexts;
    [SerializeField] private Transform tpPosition;
    [SerializeField] private bool canTp = false;
    bool wantsToTp = false;

    private void Awake()
    {
        if (baseTexts.Count != 0)
        {
            televisionText.ReplaceTexts(baseTexts);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (enterTexts.Count != 0)
            {
                televisionText.ReplaceTexts(enterTexts);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (exitTexts.Count != 0)
            {
                televisionText.ReplaceTexts(exitTexts);
            }
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (canTp)
        {
            if (collision.gameObject.CompareTag("Player") && wantsToTp)
            {
                SoundControl.Instance.StartMusic();
                collision.gameObject.transform.position = tpPosition.position;
            }
        }
    }

    public void OnInteract(InputAction.CallbackContext input) {
        if (input.performed) {
            wantsToTp = true;
            Debug.Log("wants to tp");
        }
        else if(input.canceled) {
            wantsToTp = false;
            Debug.Log("dont wants to tp");
        }
    }

}
