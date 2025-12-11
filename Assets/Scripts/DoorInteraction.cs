using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = 90f; // How far the door rotates
    public float openSpeed = 2f;  // How fast it opens/closes
    public bool isOpen = false;   // Current state of the door

    private Quaternion closedRotation;
    private Quaternion openRotation;

    [Header("Player Detection")]
    public float interactDistance = 3f; // How close the player must be
    private Transform player;

    void Start()
    {
        // Save initial rotation and calculate target open rotation
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));

        // Find the player in the scene (requires Player tag)
        player = GameObject.FindWithTag("Player")?.transform;
    }

    void Update()
    {
        // Smoothly rotate the door
        if (isOpen)
            transform.rotation = Quaternion.Slerp(transform.rotation, openRotation, Time.deltaTime * openSpeed);
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, closedRotation, Time.deltaTime * openSpeed);
    }

    // ✅ This is the function your PlayerController will call
    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }

    // Optional: visualize interaction range in Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}
