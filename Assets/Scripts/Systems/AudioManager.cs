using System.Collections.Generic;
using UnityEngine;
using IdleFishing.Core;

namespace IdleFishing.Systems
{
    /// <summary>
    /// Manages all audio playback (SFX and music).
    /// Subscribes to game events to play appropriate sounds.
    /// Handles volume control and audio pooling for performance.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [System.Serializable]
        public class SoundEffect
        {
            public string soundName;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
            public bool randomPitch = false;
            [Range(0.8f, 1.2f)] public float pitchMin = 0.9f;
            [Range(0.8f, 1.2f)] public float pitchMax = 1.1f;
        }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Sound Effects")]
        [SerializeField] private List<SoundEffect> soundEffects = new List<SoundEffect>();

        [Header("Music")]
        [SerializeField] private AudioClip backgroundMusic;

        [Header("Volume Settings")]
        [SerializeField] [Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.7f;
        [SerializeField] [Range(0f, 1f)] private float sfxVolume = 1f;

        // Sound dictionary for fast lookup
        private Dictionary<string, SoundEffect> soundDictionary;

        #region Initialization

        private void Awake()
        {
            // Create audio sources if not assigned
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }

            // Build sound dictionary
            BuildSoundDictionary();
        }

        private void Start()
        {
            // Subscribe to events
            GameEvents.OnPlaySound += PlaySound;
            GameEvents.OnMusicChange += PlayMusic;

            // Start background music
            if (backgroundMusic != null)
            {
                PlayBackgroundMusic();
            }

            // Apply volume settings
            UpdateVolumes();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            GameEvents.OnPlaySound -= PlaySound;
            GameEvents.OnMusicChange -= PlayMusic;
        }

        private void BuildSoundDictionary()
        {
            soundDictionary = new Dictionary<string, SoundEffect>();

            foreach (var sfx in soundEffects)
            {
                if (!soundDictionary.ContainsKey(sfx.soundName))
                {
                    soundDictionary.Add(sfx.soundName, sfx);
                }
                else
                {
                    Debug.LogWarning($"[AudioManager] Duplicate sound name: {sfx.soundName}");
                }
            }

            Debug.Log($"[AudioManager] Loaded {soundDictionary.Count} sound effects");
        }

        #endregion

        #region Sound Effects

        /// <summary>
        /// Plays a sound effect by name
        /// </summary>
        public void PlaySound(string soundName)
        {
            if (string.IsNullOrEmpty(soundName))
                return;

            if (soundDictionary.TryGetValue(soundName, out SoundEffect sfx))
            {
                if (sfx.clip != null)
                {
                    float volume = sfx.volume * sfxVolume * masterVolume;

                    if (sfx.randomPitch)
                    {
                        float pitch = Random.Range(sfx.pitchMin, sfx.pitchMax);
                        PlaySoundWithPitch(sfx.clip, volume, pitch);
                    }
                    else
                    {
                        sfxSource.PlayOneShot(sfx.clip, volume);
                    }
                }
                else
                {
                    Debug.LogWarning($"[AudioManager] Sound '{soundName}' has no audio clip assigned!");
                }
            }
            else
            {
                // Sound not found - this is normal for placeholder sounds
                // Debug.LogWarning($"[AudioManager] Sound '{soundName}' not found in dictionary");
            }
        }

        /// <summary>
        /// Plays a sound with custom pitch
        /// </summary>
        private void PlaySoundWithPitch(AudioClip clip, float volume, float pitch)
        {
            // Create temporary audio source for pitch variation
            GameObject tempGO = new GameObject("TempAudio");
            AudioSource tempSource = tempGO.AddComponent<AudioSource>();
            tempSource.clip = clip;
            tempSource.volume = volume;
            tempSource.pitch = pitch;
            tempSource.Play();

            // Destroy after clip finishes
            Destroy(tempGO, clip.length / pitch);
        }

        #endregion

        #region Music

        /// <summary>
        /// Plays background music
        /// </summary>
        private void PlayBackgroundMusic()
        {
            if (musicSource != null && backgroundMusic != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.volume = musicVolume * masterVolume;
                musicSource.Play();
                Debug.Log("[AudioManager] Background music started");
            }
        }

        /// <summary>
        /// Changes music track
        /// </summary>
        public void PlayMusic(string musicName)
        {
            // TODO: Implement music track switching
            Debug.Log($"[AudioManager] Music change requested: {musicName}");
        }

        /// <summary>
        /// Stops music
        /// </summary>
        public void StopMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }

        #endregion

        #region Volume Control

        /// <summary>
        /// Sets master volume
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        /// <summary>
        /// Sets music volume
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        /// <summary>
        /// Sets SFX volume
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
        }

        /// <summary>
        /// Updates audio source volumes
        /// </summary>
        private void UpdateVolumes()
        {
            if (musicSource != null)
            {
                musicSource.volume = musicVolume * masterVolume;
            }
        }

        /// <summary>
        /// Mutes all audio
        /// </summary>
        public void MuteAll(bool mute)
        {
            if (musicSource != null)
                musicSource.mute = mute;
            if (sfxSource != null)
                sfxSource.mute = mute;
        }

        #endregion

        #region Public Getters

        public float GetMasterVolume() => masterVolume;
        public float GetMusicVolume() => musicVolume;
        public float GetSFXVolume() => sfxVolume;

        #endregion

        #region Debug

        [ContextMenu("Play Test Sound")]
        private void DebugPlayTestSound()
        {
            PlaySound("upgrade_purchased");
        }

        [ContextMenu("Play All Sounds")]
        private void DebugPlayAllSounds()
        {
            foreach (var sfx in soundEffects)
            {
                Debug.Log($"Playing: {sfx.soundName}");
                PlaySound(sfx.soundName);
            }
        }

        #endregion
    }
}
