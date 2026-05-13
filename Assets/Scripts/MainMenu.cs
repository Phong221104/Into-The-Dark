using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("Scene 1");
    }

    public void LoadControl()
    {
        SceneManager.LoadScene("Control");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
