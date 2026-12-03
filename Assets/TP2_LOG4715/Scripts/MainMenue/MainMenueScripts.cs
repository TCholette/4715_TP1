using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

public class MainMenueScripts : MonoBehaviour
{
    [SerializeField] private Button play;
    [SerializeField] private Button option;
    [SerializeField] private Button quit;
    [SerializeField] private GameObject optionsMenu;

    private void Awake()
    {
        RuntimeManager.StudioSystem.setParameterByNameWithLabel("stage", "TitleScreen");
        play.onClick.AddListener(() => Play());
        quit.onClick.AddListener(() => Application.Quit());
        option.onClick.AddListener(() => optionsMenu.SetActive(true));
    }

    private void Play() {
        SoundControl.Instance.StopMusic();
        UnityEngine.SceneManagement.SceneManager.LoadScene("SceneOfficielle");
    }

}
