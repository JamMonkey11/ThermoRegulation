using UnityEngine;

public class GoToMenu : MonoBehaviour
{
    public void LoadMenu()
    {
        Debug.Log("Go To Menu");
        ManageScenes.instance.loadScene("Title");    
    }
}
