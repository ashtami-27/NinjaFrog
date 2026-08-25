using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(Now());
        }
    }
    IEnumerator Now()
    {
        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene(3);
    }
}