using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeButton : MonoBehaviour
{
    public static void playButton()
    {
        SceneManager.LoadScene("MainGame");
    }
}
