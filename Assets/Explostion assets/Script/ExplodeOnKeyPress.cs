using UnityEngine;
using UnityEngine.InputSystem; // ✅ Use the new Input System

public class PlayAnimationAndDisappear : MonoBehaviour
{
    public Animator animator;
    public GameObject engine;  // The engine object to hide
    private bool exploded = false;
    private float timer = 0f;

    void Update()
    {
        // ✅ Use Keyboard.current for new Input System
        if (!exploded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            animator.SetTrigger("Explode");
            exploded = true;
            timer = 0f;
        }

        if (exploded)
        {
            timer += Time.deltaTime;
            if (timer >= 2f)
            {
                engine.SetActive(false); // Hide after 2 seconds
                exploded = false;
            }
        }
    }
}
