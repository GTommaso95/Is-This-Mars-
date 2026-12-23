using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndLevel : MonoBehaviour
{
    public AudioClip flagSound;
    public Animator fadeAnimator;
    public GameObject fadeComponent;

    private bool reached;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (reached || !collision.CompareTag("Player")) return;

        reached = true;

        AudioManager.Instance.PlaySound(flagSound);

        StartCoroutine(LoadNextLevelAfterMusic());
    }

    IEnumerator LoadNextLevelAfterMusic()
    {
        // Aspetta la durata della musica
        yield return new WaitForSeconds(flagSound.length);

        fadeComponent.SetActive(true);

        // Avvia FadeOut
        fadeAnimator.Play("FadeOut", 0, 0f);

        //Aspetta la fine dell'animazione
        yield return new WaitUntil(() =>
            fadeAnimator.GetCurrentAnimatorStateInfo(0).IsName("FadeOut") &&
            fadeAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f
        );

        CheckpointManager.Reset();

        int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextLevel < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextLevel);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }
}