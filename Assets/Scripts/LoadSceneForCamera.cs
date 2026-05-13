using UnityEngine;

public class LoadSceneForCamera : MonoBehaviour
{
    public static LoadSceneForCamera instance;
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
}