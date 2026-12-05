using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeButton : MonoBehaviour
{
    public void playButton()
    {
        SceneManager.LoadScene("MainGame");
    }
}
