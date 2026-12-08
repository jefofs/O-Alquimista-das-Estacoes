
using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("attack-sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] public AudioClip attackSound;

    public void PlayAttackSound()
    {
        if (attackSound == null || audioSource == null)
            return;

        audioSource.PlayOneShot(attackSound);
    }
}

