using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Door : MonoBehaviour
{
    [Tooltip("Only a key with the same Key ID can unlock this door. Door A = 1, Door B = 2, Door C = 3.")]
    public int requiredKeyID = 1;
    public string doorName = "Storage Door";
    public bool isLocked = true;
    public AudioClip openSound;
    public AudioClip lockedSound;

    private bool isOpen;
    private AudioSource audioSource;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public string TryOpen(PlayerInteract player)
    {
        if (isOpen) return "";

        if (isLocked && !player.HasKey(requiredKeyID))
        {
            PlaySound(lockedSound);
            FullSoundGhostTestController.BroadcastSound(transform.position, 0.45f);
            return "Locked. You need a key.";
        }

        isLocked = false;
        isOpen = true;
        transform.Rotate(0, 90, 0);

        PlaySound(openSound);

        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
            doorCollider.enabled = false;

        FullSoundGhostTestController.BroadcastSound(transform.position, 0.6f);
        return "Door opened!";
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}