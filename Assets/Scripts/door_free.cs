using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DoorInteract : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 5f;

    [Header("Door Sounds")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    private Quaternion closedRotation;
    private AudioSource audioSource;
    private bool isOpen;

    private void Awake()
    {
        closedRotation = transform.localRotation;
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void Update()
    {
        Quaternion targetRotation = isOpen
            ? closedRotation * Quaternion.Euler(0f, openAngle, 0f)
            : closedRotation;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime
        );
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            Debug.Log("Door Opening");

            if (openSound != null)
                audioSource.PlayOneShot(openSound);
        }
        else
        {
            Debug.Log("Door Closing");

            if (closeSound != null)
                audioSource.PlayOneShot(closeSound);
        }

        FullSoundGhostTestController.BroadcastSound(transform.position, 0.6f);
    }

    public bool IsOpen()
    {
        return isOpen;
    }
}