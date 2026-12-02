using UnityEngine;
using UnityEngine.UI;

public class MainMenueScripts : MonoBehaviour
{
    [SerializeField] private Button play;
    [SerializeField] private Button option;
    [SerializeField] private Button quit;

    private void Awake()
    {
        play.onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene("SceneOfficielle"));
        quit.onClick.AddListener(() => Application.Quit());
    }
}
