using UnityEngine;

public class LoadSceneForUI : MonoBehaviour
{
    public static LoadSceneForUI instance;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
