using UnityEngine;
using System;

public class InteractableObject : MonoBehaviour
{
    public float interactTime;
    public string interactText;

    public event Action interactionComplete;

    public void CompleteInteraction()
    {
        interactionComplete?.Invoke();
    }
}
