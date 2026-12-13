using UnityEngine;
using UnityEngine.InputSystem;

public class CrankManager : MonoBehaviour
{
    public bool isCranking = false;
    [SerializeField] private Collider2D crankArea;
    [SerializeField] private Collider2D playerCollider;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PowerManager powerManager;

    [SerializeField] private GameObject crankMenu;
    [SerializeField] private Transform crankHandle;
    [SerializeField] private float crankSpeed;
    [SerializeField] private SpriteRenderer crankFill;
    float crankFillStartHeight;

    private Vector2 aimInput;

    [SerializeField] private AudioSource crankAudioSource;

    public void GetCrankInput(InputAction.CallbackContext ctx)
    {
        var i = ctx.ReadValue<float>();
        bool playerInRange = crankArea.IsTouching(playerCollider);
        if (i == 1 && playerInRange == true)
        {
            isCranking = true;
        } else
        {
            isCranking = false;
        }
    }

    public void GetAimInput(InputAction.CallbackContext ctx)
    {
        aimInput = ctx.ReadValue<Vector2>();
    }

    private void Start()
    {
        lastPos = crankEndpoint.position;
        crankFillStartHeight = crankFill.size.y;
    }

    private void Update()
    {
        playerController.isCranking = isCranking;

        if (isCranking)
        {
            crankMenu.SetActive(true);
            Crank();
        }
        else
        {
            crankAudioSource.volume = 0;
            crankMenu.SetActive(false);
        }
    }

    [SerializeField] private Transform crankEndpoint;
    Vector2 lastPos;

    private void Crank()
    {
        

        Vector2 direction = Camera.main.ScreenToWorldPoint(aimInput) - crankHandle.position;
        Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);
        rotation *= Quaternion.Euler(0, 0, 0);
        crankHandle.rotation = Quaternion.Slerp(crankHandle.rotation, rotation, Time.deltaTime * crankSpeed);
        
        float genSpeed = Vector2.Distance(lastPos, crankEndpoint.position);
        powerManager.CrankGeneration(genSpeed);

        lastPos = crankEndpoint.position;
        
        float barHeight = (powerManager.wear / powerManager.maxWear) * crankFillStartHeight;
        crankFill.size = new Vector2(crankFill.size.x, barHeight);

        crankAudioSource.volume = genSpeed/3;
        Debug.Log(genSpeed);
    }
}
