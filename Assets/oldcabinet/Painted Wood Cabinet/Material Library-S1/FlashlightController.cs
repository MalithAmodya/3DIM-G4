using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FlashlightController : MonoBehaviour
{
    [Header("Flashlight Settings")]
    public Light PointLight05;              // Assign pointlight 
    public float maxIntensity = 5f;         // Maximum brightness of the light
    public float drainRate = 5f;            // Battery drains per second
    public float maxBattery = 100f;         // Maximum battery level
    private float currentBattery;

    [Header("Battery UI (Circle Indicators)")]
    public Image[] batteryCircles;         // Assign circle images in inspector
    public Text chargeMessage;              // "Fully Charged" text

    [Header("Blinking Settings")]
    public float blinkSpeed = 0.2f;         // How fast light blinks when low
    public AudioSource beepSound;           // Optional beep sound for low battery

    private bool isBlinking = false;

    void Start()
    {
        currentBattery = maxBattery;
        UpdateBatteryUI();
    }

    void Update()
    {
        // 1️⃣ Drain battery
        if (currentBattery > 0f)
        {
            currentBattery -= drainRate * Time.deltaTime;
            currentBattery = Mathf.Max(currentBattery, 0f);

            float ratio = currentBattery / maxBattery;

            // Control light intensity
            if (PointLight05 != null)
                PointLight05.intensity = ratio * maxIntensity;

            // Update circles
            UpdateBatteryUI();

            // When low, start blinking
            if (ratio < 0.2f && !isBlinking)
                StartCoroutine(BlinkLight());
        }
        else
        {
            // Turn off light completely
            if (PointLight05 != null)
                PointLight05.enabled = false;
        }
    }

    void UpdateBatteryUI()
    {
        float ratio = currentBattery / maxBattery;
        int activeCircles = Mathf.RoundToInt(ratio * batteryCircles.Length);

        // Update circle colors
        for (int i = 0; i < batteryCircles.Length; i++)
        {
            if (i < activeCircles)
                batteryCircles[i].color = Color.green;
            else
                batteryCircles[i].color = Color.gray;
        }

        // If battery is very low — make all red
        if (ratio <= 0.2f)
        {
            foreach (var circle in batteryCircles)
                circle.color = Color.red;
        }
    }

    IEnumerator BlinkLight()
    {
        isBlinking = true;

        while (currentBattery / maxBattery < 0.2f && currentBattery > 0f)
        {
            if (PointLight05 != null)
                PointLight05.enabled = !PointLight05.enabled;  // Toggle on/off

            if (beepSound != null)
                beepSound.Play();

            yield return new WaitForSeconds(blinkSpeed);
        }

        // Ensure light turns back on when above low level
        if (PointLight05 != null)
            PointLight05.enabled = true;

        isBlinking = false;
    }

    // Simulated recharge (you can trigger this with a trigger zone)
    public IEnumerator RechargeBattery()
    {
        if (chargeMessage != null)
            chargeMessage.gameObject.SetActive(true);

        while (currentBattery < maxBattery)
        {
            currentBattery += 30f * Time.deltaTime;
            currentBattery = Mathf.Min(currentBattery, maxBattery);

            UpdateBatteryUI();

            yield return null;
        }

        if (PointLight05 != null)
            PointLight05.enabled = true;

        yield return new WaitForSeconds(2f);
        if (chargeMessage != null)
            chargeMessage.gameObject.SetActive(false);
    }
}
