using UnityEngine;

public class tempoSceneScript : MonoBehaviour
{
    void Awake()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SceneOfficielle");
    }
}
