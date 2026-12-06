using UnityEngine;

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

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameManager = Object.FindFirstObjectByType<GameManager>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && snapSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (isSnapped || coreTarget == null) return;

        if (isEnteringCore)
        {
            // Mueve la gema suavemente hacia el centro del núcleo
            transform.position = Vector3.Lerp(transform.position, coreTarget.position, snapSpeed * Time.deltaTime);

            float distance = Vector3.Distance(transform.position, coreTarget.position);
            if (distance <= 0.05f)
            {
                SnapToCore();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Core") || other.name.Contains("Core") || other.name.Contains("Nucleo"))
        {
            isEnteringCore = true;

            if (rb != null)
            {
                rb.useGravity = false;
            }
        }
    }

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

        //Desactivamos el agarre de VR para que el jugador no la mueva más
        Component grabComponent = GetComponent("XRGrabInteractable");
        if (grabComponent != null)
        {
            ((MonoBehaviour)grabComponent).enabled = false;
        }

        // Reproducimos el sonido de éxito
        if (snapSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(snapSound);
        }

        // Avisamos al GameManager
        if (gameManager != null)
        {
            gameManager.AddGem();
        }

        Debug.Log("¡Gema asegurada!");
    }
}