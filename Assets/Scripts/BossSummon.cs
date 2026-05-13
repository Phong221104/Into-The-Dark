using UnityEngine;

public class BossSummon : MonoBehaviour
{
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform summonPosition;
    [SerializeField] private GameObject roomDoor;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        if (collision.CompareTag("Player"))
        {
            if (collision.GetComponent<PlayerCombat>().hasKey)
            {
                roomDoor.SetActive(true);
                Instantiate(bossPrefab, summonPosition.position, Quaternion.identity);
            }
        }
    }
}
