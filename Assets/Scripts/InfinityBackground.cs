using UnityEngine;
using UnityEngine.SceneManagement;

public class InfinityBackground : MonoBehaviour
{
    public Transform mainCamera;
    public Transform middleBackground;
    public Transform sideBackground;
    public float length;

    void Update()
    {
        if (mainCamera == null) return;

        if (mainCamera.position.x > middleBackground.position.x)
        {
            TeleBackground(Vector3.right);
        }
        else if (mainCamera.position.x < middleBackground.position.x)
        {
            TeleBackground(Vector3.left);
        }
    }

    void TeleBackground(Vector3 direction)
    {
        sideBackground.position = middleBackground.position + direction * length;

        Transform temp = middleBackground;
        middleBackground = sideBackground;
        sideBackground = temp;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        AssignCamera();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AssignCamera();
    }

    void AssignCamera()
    {
        if (Camera.main != null)
        {
            mainCamera = Camera.main.transform;
        }
    }
}