using UnityEngine;

namespace CubeFight.Audio
{
  /// <summary>Sons de pulo, tiro e morte para cubos (jogador e inimigo).</summary>
  public class CubeSfx : MonoBehaviour
  {
    static AudioClip jumpClip;
    static AudioClip shootClip;
    static AudioClip deathClip;
    static bool clipsLoaded;

    AudioSource source;

    void Awake()
    {
      EnsureClips();
      source = GetComponent<AudioSource>();
      if (source == null)
      {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
      }
    }

    static void EnsureClips()
    {
      if (clipsLoaded)
        return;

      jumpClip = Resources.Load<AudioClip>("Audio/cube_jump");
      shootClip = Resources.Load<AudioClip>("Audio/cube_shoot");
      deathClip = Resources.Load<AudioClip>("Audio/cube_death");
      clipsLoaded = true;
    }

    public void PlayJump()
    {
      Play(jumpClip, 0.5f, Random.Range(0.92f, 1.08f));
    }

    public void PlayShoot()
    {
      Play(shootClip, 0.45f, Random.Range(0.95f, 1.05f));
    }

    public void PlayDeath()
    {
      Play(deathClip, 0.65f, Random.Range(0.9f, 1f));
    }

    void Play(AudioClip clip, float volume, float pitch)
    {
      if (clip == null || source == null)
        return;

      source.pitch = pitch;
      source.PlayOneShot(clip, volume);
    }
  }
}
