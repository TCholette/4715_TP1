using System;
using TMPro;
using UnityEngine;

public class PlayerEventManager : MonoBehaviour
{
    public static PlayerEventManager Instance;

    [SerializeField] private UiFader _fader;
    [SerializeField] private TextMeshProUGUI _deathCountText;
    private int _deathCount;

    public static event Action OnPlayerDeath;
    public static event Action<int> OnPlayerCheckpoint;

    private void Awake()
    {
        OnPlayerDeath = null;
        OnPlayerCheckpoint = null;
        Instance = this;
        OnPlayerDeath += Die;
    }

    bool isDying = false;

    public void Die()
    {
        if (isDying) return;
        _deathCount++;
        _deathCountText.text = "Morts: " + _deathCount;
        GetComponent<PlatformerCharacter2D>().RunDeathAnim();
        isDying = true;
        GetComponent<PlatformerCharacter2D>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<Rigidbody2D>().simulated = false;
        UiFader.Instance.SetBaseAlpha(1, false, after: () => {
            gameObject.transform.position = CheckPointManager.currentActiveCheckPoint.startZone.position;
            isDying = false;
            GetComponent<Rigidbody2D>().simulated = true;
            GetComponent<PlatformerCharacter2D>().RunRespawnAnim();
            UiFader.Instance.SetBaseAlpha(0, false, after: () =>
            {
                GetComponent<PlatformerCharacter2D>().enabled = true;
            }); 
        });
    }

    public void RunDeath()
    {
        foreach (Action handler in OnPlayerDeath.GetInvocationList())
        {
            handler?.Invoke();
        }
    }

    public void RunCheckpoint(int index)
    {
        foreach (Action<int> handler in OnPlayerCheckpoint.GetInvocationList())
        {
            handler?.Invoke(index);
        }
    }
}
