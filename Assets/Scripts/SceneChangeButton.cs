using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeButton : MonoBehaviour
{
    public static void playButton()
    {
        SceneManager.LoadScene("MainGame");

        Debug.Log(SceneManager.GetActiveScene().name);
    }
    public static void backToTitle()
    {
        Debug.Log(SceneManager.GetActiveScene().name);
        SceneManager.LoadScene("Title");
    }
}
