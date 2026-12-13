using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class WendigoRun : MonoBehaviour
{
    public float speed;
    [SerializeField] private float speedScaling;
    public float turnSpeed;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    private Transform generatorTransform;
    private LightFlicker lights;

    [SerializeField] private float blackoutDuration;
    [SerializeField] private float switchPhaseTimeMin, switchPhaseTimeMax;
    float nextSwitchTime;
    float lastSwitch;

    [SerializeField] private float attackChance, lureChance;
    [SerializeField] private float attackChanceScaling, lureChanceScaling;
    [SerializeField] private float playerDistanceSpeedup;
    [SerializeField] private float generatorDamage;

    [SerializeField] private GameObject[] lureObjects;
    [SerializeField] private float lureForce;
    [SerializeField] private PowerManager powerManager;
    [SerializeField] private PlayerController playerController;

    [SerializeField] private SpriteRenderer headRenderer;
    [SerializeField] private Sprite[] heads;
    [SerializeField] private float stageSwitchTime = 30;
    [SerializeField] private int currentStage = 0;

    public float instantAttackChance = 0.5f;
    [SerializeField] private float instantAttackChanceScaling;

    [SerializeField] GameObject eyeParticleA, eyeParticleB;

    [SerializeField] GameObject deadSkull;

    [SerializeField] private Sprite[] numbers;
    [SerializeField] private Image angerNumber;

    [SerializeField] private AudioClip[] attackSound;
    [SerializeField] private AudioClip hurtSound;

    bool attackSoundReady = true;

    public Phase phase;
    public enum Phase { 
        idle,
        attack,
        lure
    }

    void Start()
    {
        generatorTransform = GameObject.Find("Generator").transform;
        lights = GameObject.Find("LightManager").GetComponent<LightFlicker>();
        animator.speed = speed / 4;
        
        nextSwitchTime = Random.Range(switchPhaseTimeMin, switchPhaseTimeMax);
        SwitchPhase(Phase.idle);

        headRenderer.sprite = heads[0];
        StartCoroutine(StageSwitch());
    }

    // Update is called once per frame
    void Update()
    {
        if (powerManager.power < 0)
        {
            DoLoseStuff();
            return;
        }

        animator.SetFloat("Distance", Vector2.Distance(transform.position, generatorTransform.position));

        if (phase == Phase.idle)
        {
            float powerMulti = powerManager.power / 10;
            if (powerMulti < 0.1f) { powerMulti = 0.1f; }
            if (Time.time > lastSwitch + (nextSwitchTime - playerController.distanceToGenerator * playerDistanceSpeedup) * powerMulti)
            {
                float rand = Random.value;
                if (rand < attackChance)
                {
                    SwitchPhase(Phase.attack);
                } else if (rand < lureChance + attackChance)
                {
                    SwitchPhase(Phase.lure);
                }
                else
                {
                     SwitchPhase(Phase.idle);
                }
            }
        } else if (phase == Phase.attack)
        {
            Vector2 direction = generatorTransform.position - transform.position;
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);
            rotation *= Quaternion.Euler(0, 0, 90);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * turnSpeed);
            if (powerManager.power > Vector2.Distance(transform.position, generatorTransform.position) - 3 && attackSoundReady == true)
            {
                SFXManager.instance.PlayRandomSFXClip(attackSound, transform, 0.25f);
                attackSoundReady = false;
            }
            float appliedSpeed = speed;
            if (powerManager.power < Vector2.Distance(transform.position, generatorTransform.position))
            {
                appliedSpeed *= 5;
            }

            rb.linearVelocity = transform.right * appliedSpeed;


            if (Vector2.Distance(transform.position, generatorTransform.position) < 5.9)
            {
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                animator.speed = appliedSpeed / 4;
            }
        }
        else if (phase == Phase.lure)
        {
            GameObject _battery = Instantiate(lureObjects[Random.Range(0, lureObjects.Length)], transform.position, Quaternion.identity) as GameObject;
            Vector2 rand = Random.insideUnitCircle.normalized;
            _battery.transform.position = rand * (powerManager.power + 1);
            _battery.GetComponent<Rigidbody2D>().AddForce(-rand * lureForce, ForceMode2D.Impulse);
            phase = Phase.idle;
        }
    }

    private void SwitchPhase(Phase _phase)
    {
        lastSwitch = Time.time;
        nextSwitchTime = Random.Range(switchPhaseTimeMin, switchPhaseTimeMax);
        rb.linearVelocity = Vector2.zero;

        //random position
        Vector2 rand = Random.insideUnitCircle.normalized;
        transform.position =  rand * 20;

        //look at center, turn 45 degrees either direction
        Vector2 direction = generatorTransform.position - transform.position;
        Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);
        rotation *= Quaternion.Euler(0, 0, Random.Range(60, 120));
        transform.rotation = rotation;

        //set phase
        phase = _phase;
        Debug.Log(phase);

        if (phase == Phase.attack)
        {
            attackSoundReady = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Lightning"))
        {
            lights.Blackout(blackoutDuration);
            SwitchPhase(Phase.idle);
            animator.Play("Run");
        }
    }

    public void InstantAttackCheck()
    {
        if (Random.value < instantAttackChance && phase == Phase.idle)
        {
            SwitchPhase(Phase.attack);
        }
    }

    public void HitGenerator()
    {
        powerManager.WendigoDrain(generatorDamage);
    }

    private IEnumerator StageSwitch()
    {
        yield return new WaitForSeconds(stageSwitchTime);
        yield return new WaitUntil(() => phase == Phase.idle);
        currentStage++;
        angerNumber.sprite = numbers[currentStage];
        headRenderer.sprite = heads[currentStage];
        speed += speedScaling;
        attackChance += attackChanceScaling;
        lureChance += lureChanceScaling;
        instantAttackChance += instantAttackChanceScaling;
        if (currentStage == 6)
        {
            eyeParticleA.SetActive(true);
            eyeParticleB.SetActive(true);
        }
        if (currentStage >= 11) //AFTER stage 11
        {
            SwitchPhase(Phase.attack);
            yield return new WaitUntil(()=> phase == Phase.idle);
            DoWinStuff();
        } else
        {
            StartCoroutine(StageSwitch());
        }
    }

    private void DoLoseStuff()
    {
        this.gameObject.SetActive(false);
    }

    private void DoWinStuff()
    {
        lights.Blackout(0.25f);
        deadSkull.SetActive(true);
        powerManager.hasWon = true;
        playerController.enabled = false;
        playerController.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        this.gameObject.SetActive(false);
    }
}
