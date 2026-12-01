using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interaction : MonoBehaviour
{
    private IInteracble InteractableInRange;
    public AudioClip Notifaction;

    public AudioSource Noti;
    public GameObject interactIcon;
    void Start()
    {
        interactIcon.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            InteractableInRange?.Interact();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IInteracble interactable) && interactable.Caninteract())
        {
            
            InteractableInRange = interactable;
            interactIcon.SetActive(true);
            Noti.PlayOneShot(Notifaction);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteracble interactable) && interactable == InteractableInRange)
        {
            InteractableInRange = null;
            interactIcon.SetActive(false);
        }
    }
}
