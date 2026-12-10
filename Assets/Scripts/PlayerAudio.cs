using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("attack-sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] public AudioClip attackSound;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void PlayAttackSound()
    {
        if (attackSound == null || audioSource == null)
        {
            Debug.LogWarning("PlayerAudio: attackSound ou audioSource não atribuído.", this);
            return;
        }

        audioSource.PlayOneShot(attackSound);
    }
}
