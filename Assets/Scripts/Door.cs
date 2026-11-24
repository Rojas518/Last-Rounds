using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [Header("Door Settings")]
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private float rotationSpeed = 60f;

    private bool isOpen = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        // save initial rotation
        closedRotation = transform.localRotation;

        // set the target open rotation
        openRotation = closedRotation * Quaternion.Euler(0f, 0f, openAngle);
    }

    void Update()
    {
        // determine the target rotation
        Quaternion targetRotation =
            isOpen ? openRotation : closedRotation;

        // smoothly rotate the door
        transform.localRotation =
            Quaternion.RotateTowards(
                transform.localRotation,
                targetRotation,
                rotationSpeed * Time.deltaTime);
    }

    public void Interact()
    {
        isOpen = !isOpen;

        Debug.Log(gameObject.name + (isOpen ? "opening" : "closing"));
    }
}