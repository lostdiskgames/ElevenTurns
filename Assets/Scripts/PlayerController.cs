using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveForce;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Animator animator;

    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    private Vector2 movementInput;
    private Vector2 aimInput;
    private float shootInput;

    [SerializeField] private PowerManager powerManager;

    [SerializeField] private Transform gun;
    [SerializeField] private Animator gunAnimator;
    [SerializeField] private Animator lightning;
    [SerializeField] private float shootCooldown;
    [SerializeField] private float gunPowerUse;
    [SerializeField] private AudioClip shootSound;

    private bool canShoot = true;
    public bool isCranking = false;

    public float distanceToGenerator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    public void GetMovementInput(InputAction.CallbackContext ctx)
    {
        movementInput = ctx.ReadValue<Vector2>();
    }

    public void GetAimInput(InputAction.CallbackContext ctx)
    {
        aimInput = ctx.ReadValue<Vector2>();
    }

    public void GetShootInput(InputAction.CallbackContext ctx)
    {
        shootInput = ctx.ReadValue<float>();
    }

    private void Update()
    {
        if (isCranking)
        {
            return;
        }

        if (canShoot)
        {
            Aim();
        }
        if (shootInput == 1 && canShoot == true)
        {
            Shoot();
        }

        distanceToGenerator = Vector2.Distance(transform.position, Vector2.zero);
    }

    private void FixedUpdate()
    {
        Movement();
    }

    private void Movement()
    {
        if (isCranking)
        {
            movementInput = Vector2.zero;
        }

        if (movementInput.magnitude == 0 && animator.GetCurrentAnimatorStateInfo(0).IsName("PlayerIdle") == false)
        {
            animator.Play("PlayerIdle");
        } else if (movementInput.magnitude > 0 && animator.GetCurrentAnimatorStateInfo(0).IsName("PlayerWalk") == false)
        {
            animator.Play("PlayerWalk");
        }
        rb.AddForce(movementInput * moveForce);

        if (rb.linearVelocity.magnitude > moveSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * moveSpeed;
        }

        if (movementInput.magnitude == 0)
        {
            if (rb.linearVelocity.magnitude < 1)
            {
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                rb.AddForce(-rb.linearVelocity.normalized * moveForce);
            }
        }
    }

    private void Aim()
    {
        Vector2 direction = Camera.main.ScreenToWorldPoint(aimInput) - gun.position;

        var sr = gun.GetComponent<SpriteRenderer>();
        if (direction.x > 0)
        {
            sprite.flipX = false;
            sr.flipY = false;
            var p = lightning.transform.localPosition;
            lightning.transform.localPosition = new Vector3(p.x, .125f, p.z);
        } else if (direction.x < 0)
        {
            sprite.flipX = true;
            sr.flipY = true;
            var p = lightning.transform.localPosition;
            lightning.transform.localPosition = new Vector3(p.x, -.125f, p.z);
        }

        Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);
        rotation *= Quaternion.Euler(0, 0, 90);
        gun.rotation = rotation;
    }

    private void Shoot()
    {
        lightning.Play("Lightning");
        gunAnimator.Play("Shoot");
        SFXManager.instance.PlaySFXClip(shootSound, transform, .4f);
        StartCoroutine(ShootCoroutine()) ;
    }

    private IEnumerator ShootCoroutine()
    {
        canShoot = false;
        powerManager.usageRate += gunPowerUse;
        yield return new WaitForSeconds(shootCooldown);
        canShoot = true;
        powerManager.usageRate -= gunPowerUse;
    }
}
