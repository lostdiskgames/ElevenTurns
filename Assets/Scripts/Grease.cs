using UnityEngine;

public class Grease : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameObject.Find("Generator").GetComponent<PowerManager>().Grease();

            Destroy(gameObject);
        }
    }
}
