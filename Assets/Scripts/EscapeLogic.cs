using UnityEngine;

public class EscapeLogic : MonoBehaviour
{
    [SerializeField] private InteractableObject interactionLogic;

    private void OnEnable()
    {
        if(interactionLogic != null)
        {
            interactionLogic.interactionComplete += Escape;
        }
    }

    private void Escape()
    {
        ManageScenes.instance.completeLevel();
        Debug.Log("escape");
    }
}
