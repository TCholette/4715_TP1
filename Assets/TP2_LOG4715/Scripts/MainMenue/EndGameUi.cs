using UnityEngine;
using UnityEngine.UI;

public class EndGameUi : MonoBehaviour
{
    [SerializeField] private Button mainMenue;
    [SerializeField] private Button retry;
    [SerializeField] private Button quit;

    private void Awake()
    {
        mainMenue.onClick.AddListener(() => Play());
        retry.onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene("TempoScene"));
        quit.onClick.AddListener(() => Application.Quit());
    }

    private void Play()
    {
        SoundControl.Instance.StopMusic();
        UnityEngine.SceneManagement.SceneManager.LoadScene("SceneOfficielle");
    }
}
