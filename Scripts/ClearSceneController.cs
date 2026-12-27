
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearSceneController : MonoBehaviour
{
    public void BackToGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}
