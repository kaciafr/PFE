using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Goblfin.SoundSystem
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance;
        
        [Header(" Volumes")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 1f;
        [Range(0f, 1f)] public float sfxVolume = 1f;


        [Header("Sources Audio")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource alertSfxSource;
        [SerializeField] private AudioSource dialogueSource;


        [Header(" Tous les SFX")]
        [SerializeField] private SoundItem[] sounds;

        [Header(" Toutes les Musiques")]
        [SerializeField] private MusicItem[] musics;
        
        [Header(" Toutes les Sound Alert")]
        [SerializeField] private AlertState[] alerts;

        private Dictionary<SoundType, SoundItem> soundDict;
        private Dictionary<MusicType, MusicItem> musicDict;
        private Dictionary<SoundAlertType, AlertState> alertSoundDict;
        
        private float trackVolume = 1f;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            InitDictionaries();
        }
        private void InitDictionaries()
        {

            soundDict = SoundUtilities.InitializeDictionary(sounds,sound => sound.type);
            musicDict = SoundUtilities.InitializeDictionary(musics,music => music.type);
            alertSoundDict = SoundUtilities.InitializeDictionary(alerts, alert => alert.type);
        }

   
        public void PlaySFX(SoundType type , float volumeScale = 1f)
        {
            if (sfxSource == null || soundDict == null) return;
            if (!soundDict.ContainsKey(type))
            {
                Debug.LogWarning("Son pas trouvé : " + type);
                return;
            }

            SoundItem sound = soundDict[type];

            if (sound.clips == null || sound.clips.Length == 0) return;

            AudioClip clip = sound.clips[Random.Range(0, sound.clips.Length)];

            if (clip == null) return;
            sfxSource.pitch = Random.Range(sound.minPitch, sound.maxPitch);

            sfxSource.PlayOneShot(clip, sound.volume * sfxVolume * masterVolume * volumeScale);
        }

        public void PlayAlertSFX(SoundAlertType type, float volumeScale = 1f)
        {
            if (alertSoundDict == null) return;
            if (!alertSoundDict.TryGetValue(type, out AlertState alert))
            {
                Debug.LogWarning("Son d'alerte introuvable : " + type);
                return;
            }

            if (alert.clip == null || alertSfxSource == null) return;

            alertSfxSource.Stop();
            alertSfxSource.clip = alert.clip;
            alertSfxSource.loop = false;
            alertSfxSource.volume = Mathf.Clamp01(alert.volume * sfxVolume * masterVolume * volumeScale);

            alertSfxSource.Play();
        }


        public void PlayMusic(MusicType type)
        {
            if (musicSource == null || musicDict == null) return;
            if (!musicDict.ContainsKey(type))
            {
                Debug.LogWarning("Musique pas trouvée : " + type);
                return;
            }

            MusicItem music = musicDict[type];

            if (music.clip == null) return;
            StopAllCoroutines();
            trackVolume = music.volume;
            if (musicSource.clip == music.clip && musicSource.isPlaying)
            {
                musicSource.volume = trackVolume * musicVolume * masterVolume;
                return;
            }
            musicSource.clip = music.clip;
            musicSource.volume = music.volume * musicVolume * masterVolume;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlayMusicWithFade(MusicType type, float fadeDuration = 1f)
        {
            if (musicSource == null || musicDict == null) return;
            if (!musicDict.ContainsKey(type)) return;

            MusicItem music = musicDict[type];

            if (music.clip == null) return;
            if (fadeDuration <= 0f || musicSource.clip == music.clip)
            {
                PlayMusic(type);
                return;
            }
            StopAllCoroutines();
            StartCoroutine(FadeMusic(music, fadeDuration));
        }

        private IEnumerator FadeMusic(MusicItem newMusic, float duration)
        {
            float startVolume = musicSource.volume;

            while (musicSource.volume > 0f)
            {
                musicSource.volume -= startVolume * Time.deltaTime / duration;
                yield return null;
            }

            musicSource.Stop();
            trackVolume = newMusic.volume;
            musicSource.loop = true;
            musicSource.clip = newMusic.clip;
            musicSource.Play();

            float targetVolume = newMusic.volume * musicVolume * masterVolume;
            while (musicSource.volume < targetVolume)
            {
                musicSource.volume += targetVolume * Time.deltaTime / duration;
                yield return null;
            }

            musicSource.volume = targetVolume;
        }

  

        private IEnumerator FadeMusicOut(float duration)
        {
            float startVolume = musicSource.volume;
            while (musicSource.volume > 0f)
            {
                musicSource.volume -= startVolume * Time.deltaTime / duration;
                yield return null;
            }
            musicSource.Stop();
            musicSource.clip = null;
        }
    
        public void SetMasterVolume(float value)
        {
            masterVolume = value;
            if (musicSource != null) musicSource.volume = trackVolume * musicVolume * masterVolume;
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = value;
            if (musicSource != null) musicSource.volume = trackVolume * musicVolume * masterVolume;
        }

        public void SetSFXVolume(float value)
        {
            sfxVolume = value;
        }
    
        public void StopMusic(float fadeDuration = 1f)
        {
            StopAllCoroutines();
            if (musicSource == null) return;

            if (fadeDuration <= 0f)
            {
                musicSource.Stop();
                musicSource.clip = null;
                return;
            }

            StartCoroutine(FadeMusicOut(fadeDuration));
        }
        
        public void StopSFX()
        {
            if (sfxSource == null) return;
            sfxSource.Stop();
            sfxSource.clip = null;
        }
        
        public void PlayDialogueLoop(SoundType type)
        {
            if (sfxSource == null || soundDict == null) return;
            if (!soundDict.ContainsKey(type)) return;
            SoundItem sound = soundDict[type];
            if (sound.clips == null || sound.clips.Length == 0) return;
            AudioClip clip = sound.clips[Random.Range(0, sound.clips.Length)];
            if (clip == null) return;
            if (dialogueSource == null || dialogueSource == sfxSource)
            {
                dialogueSource = sfxSource.gameObject.AddComponent<AudioSource>();
                dialogueSource.playOnAwake = false;
                dialogueSource.outputAudioMixerGroup = sfxSource.outputAudioMixerGroup;
                dialogueSource.spatialBlend = sfxSource.spatialBlend;
            }
            dialogueSource.clip = clip;
            dialogueSource.loop = true;
            dialogueSource.volume = sound.volume * sfxVolume * masterVolume;
            dialogueSource.Play();
        }

        public void StopDialogueLoop()
        {
            if (dialogueSource == null) return;
            dialogueSource.Stop();
            dialogueSource.clip = null;
        }
    }
}