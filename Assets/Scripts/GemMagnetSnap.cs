using UnityEngine;

/// <summary>
/// Pulls a gem into the core target when it gets close and locks it in place.
/// </summary>
public class GemMagnetSnap : MonoBehaviour
{
    [Header("Configuración del Imán")]
    [SerializeField] private Transform coreTarget;
    [SerializeField] private float snapSpeed = 8f;

    [Header("Audio")]
    [SerializeField] private AudioClip snapSound;
    private AudioSource audioSource;

    private Rigidbody rb;
    private bool isEnteringCore = false;
    private bool isSnapped = false;
    private GameManager gameManager;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private bool initialUseGravity;
    private bool initialIsKinematic;

    /// <summary>
    /// Saves the gem initial position, physics state, and finds references.
    /// </summary>
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameManager = Object.FindFirstObjectByType<GameManager>();

        initialPosition = transform.position;
        initialRotation = transform.rotation;
        if (rb != null)
        {
            initialUseGravity = rb.useGravity;
            initialIsKinematic = rb.isKinematic;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && snapSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    /// <summary>
    /// Moves the gem smoothly toward the core once it enters the trigger.
    /// </summary>
    private void Update()
    {
        if (isSnapped || coreTarget == null) return;

        if (isEnteringCore)
        {
            transform.position = Vector3.Lerp(transform.position, coreTarget.position, snapSpeed * Time.deltaTime);

            float distance = Vector3.Distance(transform.position, coreTarget.position);
            if (distance <= 0.05f)
            {
                SnapToCore();
            }
        }
    }

    /// <summary>
    /// Detects when the gem enters the core trigger zone.
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (isSnapped) return;

        if (other.CompareTag("Core") || other.name.Contains("Core") || other.name.Contains("Nucleo"))
        {
            isEnteringCore = true;

            if (rb != null)
            {
                rb.useGravity = false;
            }
        }
    }

    /// <summary>
    /// Locks the gem in the core, disables VR grab, plays sound, and notifies GameManager.
    /// </summary>
    private void SnapToCore()
    {
        if (isSnapped) return;
        isSnapped = true;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        transform.position = coreTarget.position;

        Component grabComponent = GetComponent("XRGrabInteractable");
        if (grabComponent != null)
        {
            ((MonoBehaviour)grabComponent).enabled = false;
        }

        if (snapSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(snapSound);
        }

        if (gameManager != null)
        {
            gameManager.AddGem();
        }

        Debug.Log("¡Gema asegurada!");
    }

    /// <summary>
    /// Returns the gem to its initial position and re-enables VR grab on restart.
    /// </summary>
    public void ResetGem()
    {
        isEnteringCore = false;
        isSnapped = false;

        transform.position = initialPosition;
        transform.rotation = initialRotation;

        if (rb != null)
        {
            rb.isKinematic = initialIsKinematic;
            rb.useGravity = initialUseGravity;
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        Component grabComponent = GetComponent("XRGrabInteractable");
        if (grabComponent != null)
        {
            ((MonoBehaviour)grabComponent).enabled = true;
        }
    }
}