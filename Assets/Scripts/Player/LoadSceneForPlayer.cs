using UnityEngine;

public class LoadSceneForPlayer : MonoBehaviour
{
    public static LoadSceneForPlayer instance;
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
