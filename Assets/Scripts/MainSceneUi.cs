using UnityEngine;
using UnityEngine.SceneManagement;

public class MainSceneUi : MonoBehaviour
{
    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
