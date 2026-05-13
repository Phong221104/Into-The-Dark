using UnityEngine;

public class DashStar : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerMovement>().dashPower = true;
            Destroy(gameObject);

            GameObject[] collapsePlatforms = GameObject.FindGameObjectsWithTag("CollapsePlatform");
            foreach (GameObject collapsePlatform in collapsePlatforms)
            {
                collapsePlatform.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            }
        }
    }
}
