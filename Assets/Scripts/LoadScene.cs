using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    public string targetSceneName;
    public string targetSpawnID;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.instance.nextSpawnID = targetSpawnID;
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
