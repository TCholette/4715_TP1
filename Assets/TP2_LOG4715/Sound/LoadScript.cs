using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;

public class FMODBankLoader : MonoBehaviour
{
    [SerializeField] private string nextScene = "MainMenu";

    private IEnumerator Start() {
        // Load all banks configured in FMOD Unity Settings
        RuntimeManager.LoadBank("Master");
        // RuntimeManager.LoadBank("Master.strings");

        // Wait for banks to finish loading
        while (RuntimeManager.HaveAllBanksLoaded == false)
            yield return null;

        // Load sample data
        RuntimeManager.StudioSystem.flushCommands();

        yield return null;

        SceneManager.LoadScene(nextScene);
    }
}