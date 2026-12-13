using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightFlicker : MonoBehaviour
{
    [SerializeField] private Light2D[] lights;
    [SerializeField] private float minIntensity, maxIntensity;

    [Range(1,50)]
    [SerializeField] private int smoothing;

    Queue<float> smoothQueue;
    float lastSum = 0;

    private void Start()
    {
        smoothQueue = new Queue<float>(smoothing);
    }

    private void Update()
    {
        while (smoothQueue.Count >= smoothing)
        {
            lastSum -= smoothQueue.Dequeue();
        }

        // Generate random new item, calculate new average
        float newVal = Random.Range(minIntensity, maxIntensity);
        smoothQueue.Enqueue(newVal);
        lastSum += newVal;

        var a = lastSum / (float)smoothQueue.Count;
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].intensity = a;
        } 
    }

    public void Blackout(float duration)
    {
        StartCoroutine(BlackoutRoutine(duration));
    }

    private IEnumerator BlackoutRoutine(float duration)
    {
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].enabled = false;
        }
        yield return new WaitForSeconds(duration);
        for (int i = 0;i < lights.Length; i++)
        {
            lights[i].enabled = true;
        }
    }
}
