using System.Collections;
using UnityEngine;

public class ClimbOrb : MonoBehaviour
{
    [SerializeField] private GameObject lavaPrefab;
    [SerializeField] private Transform lavaPosition;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerMovement>().climbPower = true;
            Instantiate(lavaPrefab, lavaPosition.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
