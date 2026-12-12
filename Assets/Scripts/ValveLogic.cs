using UnityEngine;

public class ValveLogic : MonoBehaviour
{
    [SerializeField] private InteractableObject interactionLogic;
    public float heatRemoved;

    private void OnEnable()
    {
        if(interactionLogic != null)
        {
            interactionLogic.interactionComplete += releaseHeat;
        }
    }

    private void releaseHeat()
    {
        LevelManager.instance.AddHeat(heatRemoved);
        Destroy(this.gameObject.GetComponent<Collider2D>());
        Destroy(this.gameObject.GetComponent<InteractableObject>());
        Destroy(this);
    }
}
