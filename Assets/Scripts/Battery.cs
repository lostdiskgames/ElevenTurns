using UnityEngine;

public class Battery : MonoBehaviour
{
    public float powerGeneration = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameObject.Find("Generator").GetComponent<PowerManager>().InstantPower(powerGeneration);

            Destroy(gameObject);
        }
    }
}
