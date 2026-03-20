using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalGoal : MonoBehaviour
{
    public string nextSceneName;
    public AudioClip portalSound;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated) return;

        if (collision.CompareTag("Player"))
        {
            activated = true;
            StartCoroutine(EnterPortal());
        }
    }

    private IEnumerator EnterPortal()
    {
        if (portalSound != null)
        {
            AudioSource.PlayClipAtPoint(portalSound, transform.position);
            yield return new WaitForSeconds(1f);
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("El campo Next Scene Name está vacío en el portal.");
        }
    }
}