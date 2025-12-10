using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    public void ExitGame()
    {
        Application.Quit();
    }
    
    public void LoadLevel1()
    {
        SceneManager.LoadScene("lvl1");
    }
}
