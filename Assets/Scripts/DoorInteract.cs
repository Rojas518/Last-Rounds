
using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteractor : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionDistance = 3f;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Press E to interact
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        Ray ray = new Ray(
            transform.position,
            transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance))
        {
            Debug.Log("Hit object: " +
                      hit.collider.gameObject.name);

            // Find a Door component on the
            // object or its parents
            Door door =
                hit.collider.GetComponentInParent<Door>();

            if (door != null)
            {
                door.ToggleDoor();
            }
            else
            {
                Debug.Log("Object is not a door");
            }
        }
        else
        {
            Debug.Log("No object detected");
        }
    }
}
