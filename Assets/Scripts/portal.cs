using UnityEngine;
using TMPro;

public class Portal : MonoBehaviour
{
    [Header("References")]
    public PlayerController playerController;   // Reference to your PlayerController
    public GameObject portalEffect;             // The portal visual (particle/light)
    public TextMeshProUGUI messageText;         // UI Text field for messages

    [Header("Settings")]
    public int bricksRequired = 15;             // How many pickups needed
    public KeyCode buildKey = KeyCode.E;        // Key used to build the portal
    public float buildRange = 3f;               // Distance for activation

    private bool portalBuilt = false;           // Has the player built the portal?
    private bool playerInRange = false;         // Is player close enough?

    void Start()
    {
        if (portalEffect != null)
            portalEffect.SetActive(false);

        if (messageText != null)
            messageText.text = "";
    }

    void Update()
    {
        // Check if player is close enough to interact
        if (playerInRange && !portalBuilt)
        {
            if (messageText != null)
                messageText.text = "Press 'E' to build the portal.";

            if (Input.GetKeyDown(buildKey))
            {
                TryBuildPortal();
            }
        }
    }

    void TryBuildPortal()
    {
        if (playerController.GetCount() >= bricksRequired)
        {
            BuildPortal();
        }
        else
        {
            if (messageText != null)
                messageText.text = "You need more bricks to build the portal!";
        }
    }

    void BuildPortal()
    {
        portalBuilt = true;

        if (portalEffect != null)
            portalEffect.SetActive(true);

        if (messageText != null)
            messageText.text = "The Portal has been built! Step inside to escape!";

        // Optional: play a sound when portal builds
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null)
            audio.Play();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            // If the portal is already built, show different message
            if (portalBuilt && messageText != null)
                messageText.text = "Step inside the portal to escape!";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (messageText != null)
                messageText.text = "";
        }
    }

    // If the player walks into a built portal, end the game
    private void OnTriggerStay(Collider other)
    {
        if (portalBuilt && other.CompareTag("Player"))
        {
            if (messageText != null)
                messageText.text = "You Escaped!";

            // Optional: freeze time or load a victory scene
            Time.timeScale = 0f;
        }
    }
}
