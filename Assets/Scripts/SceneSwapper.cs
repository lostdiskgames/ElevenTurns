using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwapper : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float fadeTime = 1.5f;

    public void StartGame()
    {
        animator.Play("FadeOut");
        StartCoroutine(LoadGame());
    }

    private IEnumerator LoadGame()
    {
        yield return new WaitForSeconds(fadeTime);
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        animator.Play("FadeOut");
        StartCoroutine(LoadMainMenu());
    }

    private IEnumerator LoadMainMenu()
    {
        yield return new WaitForSeconds(fadeTime);
        SceneManager.LoadScene("Menu");
    }
}
