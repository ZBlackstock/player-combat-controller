using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float delayBeforeFadeBlack = 2f;
    [SerializeField] private float fadeBlackDuration = 2f;
    [SerializeField] private float delayBeforeReload = 5f;


    void Update()
    {
        Application.targetFrameRate = 60;
    }

    public void ResetEncounter()
    {      
        Invoke(nameof(FadeBlackOut), delayBeforeFadeBlack);
        Invoke(nameof(ReloadScene), delayBeforeReload);
    }

    private void FadeBlackOut()
    {
        FadeBlack.Instance.Fade(true, fadeBlackDuration);
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
