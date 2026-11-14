using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Plays the death effects when the game ends: a particle burst at the player,
// a death sound, a camera shake, and a red vignette post processing effect that fades in.
public class DeathFeedback : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] ParticleSystem deathParticles;
    [SerializeField] AudioSource deathSound;
    [SerializeField] CameraFollow cameraFollow;
    [SerializeField] float shakeDuration = 0.4f;
    [SerializeField] float shakeStrength = 0.3f;
    [Tooltip("A Volume with a red Vignette. Its weight fades from 0 to 1 on death.")]
    [SerializeField] Volume deathVolume;
    [SerializeField] float fadeDuration = 0.5f;

    void Start()
    {
        deathVolume.weight = 0f;
        GameManager.Instance.OnGameOver += PlayEffects;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameOver -= PlayEffects;
    }

    void PlayEffects()
    {
        deathParticles.transform.position = player.position;
        deathParticles.Play();
        if (deathSound != null) deathSound.Play();
        cameraFollow.Shake(shakeDuration, shakeStrength);
        StartCoroutine(FadeInVignette());
    }

    IEnumerator FadeInVignette()
    {
        for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
        {
            deathVolume.weight = time / fadeDuration;
            yield return null;
        }
        deathVolume.weight = 1f;
    }
}
