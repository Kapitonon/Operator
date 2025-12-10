using UnityEngine;
using UnityEngine.SceneManagement;

public class Finishlvl2 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("title screen");
        }
    }
}
