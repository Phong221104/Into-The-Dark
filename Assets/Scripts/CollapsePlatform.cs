using System.Collections;
using UnityEngine;

public class CollapsePlatform : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine("Collapse");
        }
    }
    IEnumerator Collapse()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
}
