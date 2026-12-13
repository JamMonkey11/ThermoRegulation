using UnityEngine;
using UnityEngine.SceneManagement;

public class ManageScenes : MonoBehaviour
{
    public static ManageScenes instance {get; private set;}

    void Awake()
    {
        if(instance == null)  
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }else
        {
            Destroy(gameObject);
        }
    }

    public void loadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public void completeLevel()
    {
        if(PlayerLogic.logicInstance.stage >= 2)
        {
            loadScene("Victory");
        }else
        {
            loadScene("Store");
        }
    }

    public void SceneSwitched()
    {
        
    }
}
