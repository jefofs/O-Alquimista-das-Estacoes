using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PlayerAudio : MonoBehaviour
{
    private const string CaminhoSomAtaquePadrao = "Assets/Audio/SFX/attack-sound.mp3";
    private const string CaminhoSomDanoPadrao = "Assets/Audio/SFX/sound-hurt-wizard.mp3";

    [Header("attack-sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] public AudioClip attackSound;

    [Header("hurt-sound")]
    [SerializeField] public AudioClip hurtSound;

    private void Awake()
    {
        GarantirConfiguracaoAudio();
    }

    public static PlayerAudio ObterOuAdicionar(GameObject alvo)
    {
        if (alvo == null) return null;
        PlayerAudio audio = alvo.GetComponent<PlayerAudio>();
        return audio != null ? audio : alvo.AddComponent<PlayerAudio>();
    }

    public void PlayAttackSound()
    {
        TocarClip(attackSound, nameof(attackSound));
    }

    public void PlayHurtSound()
    {
        TocarClip(hurtSound, nameof(hurtSound));
    }

    private void GarantirConfiguracaoAudio()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
            }
        }

#if UNITY_EDITOR
        if (attackSound == null)
        {
            attackSound = AssetDatabase.LoadAssetAtPath<AudioClip>(CaminhoSomAtaquePadrao);
        }
        if (hurtSound == null)
        {
            hurtSound = AssetDatabase.LoadAssetAtPath<AudioClip>(CaminhoSomDanoPadrao);
        }
#endif
    }

    private void TocarClip(AudioClip clip, string nomeCampo)
    {
        GarantirConfiguracaoAudio();

        if (clip == null || audioSource == null)
        {
            Debug.LogWarning($"PlayerAudio: {nomeCampo} ou audioSource não atribuído.", this);
            return;
        }

        audioSource.PlayOneShot(clip);
    }
}
