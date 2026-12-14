// PagePickup.cs
// Nereye atanir: Her sayfa objesi (toplam 5 tane). Collider ozelligi "Is Trigger" olmali.
// Oyuncu yaklasinca E tusuyla toplanir; haber GameEvents uzerinden verilir.

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public class PagePickup : MonoBehaviour
{
    [Header("Tus")]
    public KeyCode interactKey = KeyCode.E;

    [Header("Oyuncu")]
    public string playerTag = "Player";

    [Header("Gorunum")]
    public bool spinWhenIdle = true;
    public float spinSpeed = 40f;
    public float bobAmplitude = 0.05f;
    public float bobFrequency = 2f;

    [Header("Yazi ve Ses (opsiyonel)")]
    public Text promptText; // "[E] Sayfayi Al" yazisi icin UI Text alani
    public string promptMessage = "[E] Sayfayi Al";
    public AudioSource pickupSound;

    [Header("Olaylar")]
    public UnityEvent OnPickedUp;
    public UnityEvent OnPlayerNear;
    public UnityEvent OnPlayerAway;

    private bool isPlayerNear;
    private bool collected;
    private Vector3 startPosition;
    private Renderer pageRenderer;
    private Collider pageCollider;

    public bool IsCollected { get { return collected; } }
    public bool IsPlayerNear { get { return isPlayerNear; } }

    void Awake()
    {
        pageRenderer = GetComponent<Renderer>();
        pageCollider = GetComponent<Collider>();
        startPosition = transform.position;

        if (pageCollider != null)
            pageCollider.isTrigger = true; // Guvenlik: inspector'da unutulsa bile acilir

        if (promptText != null)
            promptText.text = "";
    }

    void Update()
    {
        if (collected)
            return;

        if (spinWhenIdle)
            transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
        transform.position = startPosition +
            Vector3.up * Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;

        if (isPlayerNear && Input.GetKeyDown(interactKey))
            Collect();
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        if (other.CompareTag(playerTag))
        {
            isPlayerNear = true;
            if (promptText != null)
                promptText.text = promptMessage;
            if (OnPlayerNear != null) OnPlayerNear.Invoke();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (collected)
            return;

        if (other.CompareTag(playerTag))
        {
            isPlayerNear = false;
            if (promptText != null)
                promptText.text = "";
            if (OnPlayerAway != null) OnPlayerAway.Invoke();
        }
    }

    public void Collect()
    {
        if (collected)
            return;

        collected = true;
        isPlayerNear = false;

        if (pickupSound != null)
            pickupSound.Play();

        if (pageRenderer != null)
            pageRenderer.enabled = false;
        if (pageCollider != null)
            pageCollider.enabled = false;
        if (promptText != null)
            promptText.text = "";

        if (OnPickedUp != null) OnPickedUp.Invoke();

        // Haber GameManager'a: o sayaci artirir, 5 olunca kapiyi acar
        GameEvents.RaisePageCollected();
    }
}
