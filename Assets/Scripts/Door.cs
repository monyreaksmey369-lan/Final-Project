using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Door : MonoBehaviour
{
    public int requiredKeyID = 1;
    public string doorName = "Storage Door";
    public bool isLocked = true;
    public AudioClip openSound;
    public AudioClip lockedSound;

    private bool isOpen;
    private AudioSource audioSource;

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
            return "Locked. You need a key.";
        }

        isLocked = false;
        isOpen = true;
        transform.Rotate(0, 90, 0);

        PlaySound(openSound);

        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
            doorCollider.enabled = false;

        return "Door opened!";
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}