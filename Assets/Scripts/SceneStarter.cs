using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneStarter : MonoBehaviour
{
    void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        Time.timeScale = 1f;
        PlayerLogic.logicInstance.SceneStart(sceneName);
    }
}
