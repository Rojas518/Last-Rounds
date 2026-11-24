
using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightController : MonoBehaviour, IInteractable
{
    [Header("Flashlight Settings")]
    [SerializeField] private GameObject flashlight;
    [SerializeField] private Light flashlightLight;
    [SerializeField] private Transform holdPoint;

    [Header("Pickup Settings")]
    //[SerializeField] private float pickupDistance = 3f;

    private bool hasFlashlight = false;

    void Start()
    {
        // Flashlight starts turned off
        if (flashlightLight != null)
        {
            flashlightLight.enabled = false;
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // E to pick up the flashlight
        if (Keyboard.current.eKey.wasPressedThisFrame
            && !hasFlashlight)
        {
            Interact();
        }

        // F to toggle flashlight after pickup
        if (Keyboard.current.fKey.wasPressedThisFrame
            && hasFlashlight)
        {
            ToggleFlashlight();
        }
    }

    public void Interact()
    {
        Debug.Log("E pressed - checking for flashlight");

        if (flashlight == null || holdPoint == null)
        {
            Debug.LogError("Flashlight or HoldPoint not assigned!");
            return;
        }

        // Shoot a ray from the center of the camera
        //if (Physics.Raycast(transform.position,
        //                    transform.forward,
        //                    out RaycastHit hit,
        //                    pickupDistance))
        //{
        //    Debug.Log("Looking at: " + hit.collider.name);

            // Check if the object is our flashlight
        //    if (hit.transform == flashlight.transform ||
        //        hit.transform.IsChildOf(flashlight.transform))
        //    {
        PickupFlashlight();
        //    }
        //}
        //else
        //{
        //    Debug.Log("No object within pickup range");
        //}
    }

    void PickupFlashlight()
    {
        hasFlashlight = true;

        // Stop physics affecting the flashlight
        Rigidbody rb = flashlight.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // Disable flashlight colliders
        foreach (Collider col in
                 flashlight.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        // Attach flashlight to player's hold point
        flashlight.transform.SetParent(holdPoint, false);

        flashlight.transform.localPosition = Vector3.zero;
        flashlight.transform.localRotation = Quaternion.identity;

        Debug.Log("Flashlight picked up!");
    }

    void ToggleFlashlight()
    {
        if (flashlightLight == null)
            return;

        flashlightLight.enabled = !flashlightLight.enabled;

        Debug.Log("Flashlight: " +
                  (flashlightLight.enabled ? "ON" : "OFF"));
    }
}
