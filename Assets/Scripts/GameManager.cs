using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public string nextSpawnID;

    public CinemachineConfiner2D confiner;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
        foreach(var spawnPoint in spawnPoints)
        {
            if(spawnPoint.spawnID == nextSpawnID)
            {
                LoadSceneForPlayer.instance.transform.position = spawnPoint.transform.position;
                break;
            }
        }

        GameObject cameraLimit = GameObject.FindGameObjectWithTag("CameraLimit");
        if(cameraLimit != null)
        {
            Collider2D collider = cameraLimit.GetComponent<Collider2D>();
            confiner.BoundingShape2D = collider;
            confiner.InvalidateCache();
        }
    }
}
