using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PowerManager : MonoBehaviour
{
     public float power = 10;
    [SerializeField] float maxPower = 12;
    public float usageRate = 1;
    [SerializeField] float generationRate;
    float appliedRate;

    public float wear = 10;
    [SerializeField] float wearRate = 0.5f;
    public float maxWear = 10;
    float appliedWearRate = 0;

    [SerializeField] private Light2D[] lights;
    [SerializeField] private float[] lightsInitialSizes;

    [SerializeField] private WendigoRun wendigo;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private SceneSwapper sceneSwapper;

    public bool hasWon = false;

    private void Start()
    {
        appliedRate = usageRate;

        for (int i = 0; i < lights.Length; i++)
        {
            lightsInitialSizes[i] = lights[i].pointLightOuterRadius;
            lights[i].pointLightInnerRadius = lights[i].pointLightOuterRadius;
        }
    }

    public void CrankGeneration(float genSpeed)
    {
        if (genSpeed > 0.5f)
        {
            genSpeed = 0.5f;
        }
        genSpeed *= 2;
        genSpeed *= wear / maxWear;
        appliedRate = usageRate-(genSpeed * generationRate);
        appliedWearRate = wearRate * genSpeed;
    }

    float a = 0;

    private void Update()
    {
        if (hasWon == true && a == 0)
        {
            Win();
            a++;
            return;
        }

        power -= Time.deltaTime * appliedRate;
        wear -= Time.deltaTime * appliedWearRate;
        if (power > maxPower)
        {
            power = maxPower;
        }
        if (wear < 0)
        {
            wear = 0;
        }
        Darkness();
        appliedRate = usageRate;
        appliedWearRate = 0;

        if (power <= 0 && hasWon == false)
        {
            Lose();
        }
    }

    void Darkness()
    {


        for (int i = 0; i < lights.Length; i++)
        {
            var light = lights[i];
            var a = lightsInitialSizes[i] - (10 - power);
            if (a < 0) { a = 0; }
            light.pointLightInnerRadius = a;
            light.pointLightOuterRadius = a;
        }
    }

    public void InstantPower(float amount)
    {
        power += amount;
        wendigo.InstantAttackCheck();
    }

    public void Grease()
    {
        wear = maxWear;
        wendigo.InstantAttackCheck();
    }

    public void WendigoDrain(float amount)
    {
        power -= amount;
    }

    void Lose()
    {
        deathScreen.SetActive(true);
    }

    void Win()
    {
        StartCoroutine(WinRoutine());
    }

    IEnumerator WinRoutine()
    {
        yield return new WaitForSeconds(5);
        sceneSwapper.MainMenu();
    }
}
