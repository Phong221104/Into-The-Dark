using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DisablePlatform : MonoBehaviour
{
    private TilemapCollider2D collider;
    public bool playerInside;
    private void Awake()
    {
        collider = GetComponent<TilemapCollider2D>();
    }

    private void Update()
    {
        if(playerInside && Input.GetKeyDown(KeyCode.S))
        {
            StartCoroutine(Disable());
        }
    }

    IEnumerator Disable()
    {
        collider.enabled = false;
        
        yield return new WaitForSeconds(0.3f);

        collider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}
