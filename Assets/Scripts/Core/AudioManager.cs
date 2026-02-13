using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SurvivalGame.Core;

namespace SurvivalGame.Audio
{
    [System.Serializable]
    public class SoundEffect
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0.5f, 1.5f)] public float pitch = 1f;
        public bool loop;
    }

    public class AudioManager : Singleton<AudioManager>
    {
        [Header("Music")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip dayMusic;
        [SerializeField] private AudioClip nightMusic;
        [SerializeField] private AudioClip gameOverMusic;
        [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.5f;

        [Header("Sound Effects")]
        [SerializeField] private SoundEffect[] soundEffects;

        private AudioSource _musicSource;
        private Dictionary<string, SoundEffect> _sfxLookup = new Dictionary<string, SoundEffect>();
        private Queue<AudioSource> _sfxPool = new Queue<AudioSource>();
        private const int POOL_SIZE = 10;

        protected override void Awake()
        {
            base.Awake();

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.volume = musicVolume;

            // Build SFX pool
            for (int i = 0; i < POOL_SIZE; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                _sfxPool.Enqueue(src);
            }

            // Index sound effects
            if (soundEffects != null)
            {
                foreach (var sfx in soundEffects)
                    _sfxLookup[sfx.name] = sfx;
            }
        }

        private void OnEnable()
        {
            GameEvents.OnGameStart += OnGameStart;
            GameEvents.OnGameOver += OnGameOver;
            GameEvents.OnDayNightChanged += OnDayNightChanged;
            GameEvents.OnWeaponFired += OnWeaponFired;
            GameEvents.OnPlayerDied += OnPlayerDied;
            GameEvents.OnItemPickedUp += OnItemPickedUp;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= OnGameStart;
            GameEvents.OnGameOver -= OnGameOver;
            GameEvents.OnDayNightChanged -= OnDayNightChanged;
            GameEvents.OnWeaponFired -= OnWeaponFired;
            GameEvents.OnPlayerDied -= OnPlayerDied;
            GameEvents.OnItemPickedUp -= OnItemPickedUp;
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || _musicSource.clip == clip) return;
            StartCoroutine(CrossfadeMusic(clip));
        }

        public void PlaySFX(string name)
        {
            if (!_sfxLookup.TryGetValue(name, out SoundEffect sfx)) return;
            PlaySFX(sfx.clip, sfx.volume, sfx.pitch);
        }

        public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null || _sfxPool.Count == 0) return;

            var source = _sfxPool.Dequeue();
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();

            StartCoroutine(ReturnToPool(source, clip.length));
        }

        private IEnumerator ReturnToPool(AudioSource source, float delay)
        {
            yield return new WaitForSeconds(delay);
            source.Stop();
            _sfxPool.Enqueue(source);
        }

        private IEnumerator CrossfadeMusic(AudioClip newClip)
        {
            float duration = 1f;
            float elapsed = 0f;
            float startVol = _musicSource.volume;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _musicSource.volume = Mathf.Lerp(startVol, 0f, elapsed / duration);
                yield return null;
            }

            _musicSource.clip = newClip;
            _musicSource.Play();
            elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _musicSource.volume = Mathf.Lerp(0f, musicVolume, elapsed / duration);
                yield return null;
            }
        }

        // Event handlers
        private void OnGameStart() => PlayMusic(dayMusic);
        private void OnGameOver(string reason) => PlayMusic(gameOverMusic);
        private void OnDayNightChanged(bool isDay) => PlayMusic(isDay ? dayMusic : nightMusic);
        private void OnWeaponFired() => PlaySFX("shoot");
        private void OnPlayerDied() => PlaySFX("death");
        private void OnItemPickedUp(ItemData item, int qty) => PlaySFX("pickup");
    }
}
