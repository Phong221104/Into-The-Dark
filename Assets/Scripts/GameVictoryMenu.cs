using UnityEngine;

public class GameVictoryMenu : MonoBehaviour
{
    public static GameVictoryMenu instance;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        gameObject.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
