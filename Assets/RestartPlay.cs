using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RestartPlay : MonoBehaviour
{
    public void PlayRestart()
    {
        SceneManager.LoadScene("GameScene");
    }
}
