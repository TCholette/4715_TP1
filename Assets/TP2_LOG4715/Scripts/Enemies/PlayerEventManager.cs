using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerEventManager : MonoBehaviour
{
    public static PlayerEventManager Instance;

    [SerializeField] private UiFader _fader;
    [SerializeField] private TextMeshProUGUI _deathCountText;
    [SerializeField] private TextMeshProUGUI _deathCountText2;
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


    public void DeactivatePlayer()
    {
        if (ScoreManager.Instance == null) return;
        ScoreManager.Instance.isStopped = true;
        GetComponent<PlatformerCharacter2D>().Disable();
        GetComponent<Rigidbody2D>().simulated = false;
    }

    public void ReactivatePlayer()
    {
        if (ScoreManager.Instance == null) return;
        ScoreManager.Instance.isStopped = false;
        GetComponent<PlatformerCharacter2D>().Enable();
        GetComponent<Rigidbody2D>().simulated = true;
    }

    public void Die()
    {
        if (isDying) return;
        _deathCount++;
        _deathCountText.text = "Morts: " + _deathCount;
        _deathCountText2.text = _deathCountText.text;
        GetComponent<PlatformerCharacter2D>().RunDeathAnim();
        isDying = true;
        GetComponent<PlatformerCharacter2D>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<Rigidbody2D>().simulated = false;
        StartCoroutine(SetDeathBlackscreen());
    }

    private IEnumerator SetDeathBlackscreen()
    {
        UiFader.Instance.FadeDarkscreen(1f, 1f);
        yield return new WaitForSeconds(1f);
        gameObject.transform.position = CheckPointManager.currentActiveCheckPoint.startZone.position;
        isDying = false;
        GetComponent<Rigidbody2D>().simulated = true;
        GetComponent<PlatformerCharacter2D>().RunRespawnAnim();
        UiFader.Instance.FadeDarkscreen(1f, 0f);
        yield return new WaitForSeconds(1f);
        GetComponent<PlatformerCharacter2D>().enabled = true;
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
