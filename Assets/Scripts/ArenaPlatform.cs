using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ArenaPlatform : MonoBehaviour
{
    private TilemapCollider2D collider;
    public bool playerInside;
    public GameObject boss;
    private CompositeCollider2D compositeCollider;
    private void Awake()
    {
        collider = GetComponent<TilemapCollider2D>();
        compositeCollider = GetComponent<CompositeCollider2D>();
    }

    private void Start()
    {
        Collider2D[] bossCols = boss.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D bossCol in bossCols)
        {
                Physics2D.IgnoreCollision(bossCol, compositeCollider, true);
        }
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.S))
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
