using UnityEngine;

public class Perspective : MonoBehaviour
{
    [SerializeField] private SpriteRenderer thisSprite;
    [SerializeField] private Transform thisTransform;
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private Transform playerTransform;

    [SerializeField] private int bonus;

    private void Update()
    {
        if (thisTransform.position.y > playerTransform.position.y)
        {
            thisSprite.sortingOrder = playerSprite.sortingOrder - 2 + bonus; 
        } else
        {
            thisSprite.sortingOrder = playerSprite.sortingOrder + 1 + bonus;
        }
    }
}
