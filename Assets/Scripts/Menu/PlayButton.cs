using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PlayButton : MonoBehaviour
{
    public int sceneNumber;

    public void PlayGame()
    {
        SceneManager.LoadScene(sceneNumber);
    }
}
