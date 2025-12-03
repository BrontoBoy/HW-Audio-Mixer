using UnityEngine;
using UnityEngine.Audio;
using System;

public class Audio : MonoBehaviour
{
    private const float MinVolumeDb = -80f;
    private const float DbMultiplier = 20f;
    private const float VolumeEpsilon = 0.001f;
    private const float MutedVolume = 0f;
    private const float UnmutedVolume = 1f;
    private const float DefaultVolume = 0.8f;
    private const string MasterVolumeParam = "MasterVolume";
    private const string MusicVolumeParam = "MusicVolume";
    private const string SoundVolumeParam = "SoundVolume";
    
    [SerializeField] private AudioMixerGroup _masterMixerGroup;
    [SerializeField] private AudioMixerGroup _musicMixerGroup;
    [SerializeField] private AudioMixerGroup _soundMixerGroup;
    
    public event Action<bool> MuteStateChanged;
    
    private bool _isMuted = false;
    
    
    public static Audio Instance { get; private set; }
    public bool IsMuted => _isMuted;
    public static float DefaultVolumeValue => DefaultVolume;
    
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
        }
    }
    
    public void SetMusicVolume(float volumeValue)
    {
        if (_isMuted) 
            return;
        
        if (volumeValue <= VolumeEpsilon)
        {
            _musicMixerGroup.audioMixer.SetFloat(MusicVolumeParam, MinVolumeDb);
            return;
        }
        
        float volumeDb = Mathf.Log10(volumeValue) * DbMultiplier;
        _musicMixerGroup.audioMixer.SetFloat(MusicVolumeParam, volumeDb);
    }
    
    public void SetSoundVolume(float volumeValue)
    {
        if (_isMuted) 
            return;
        
        if (volumeValue <= VolumeEpsilon)
        {
            _soundMixerGroup.audioMixer.SetFloat(SoundVolumeParam, MinVolumeDb);
            return;
        }
        
        float volumeDb = Mathf.Log10(volumeValue) * DbMultiplier;
        _soundMixerGroup.audioMixer.SetFloat(SoundVolumeParam, volumeDb);
    }
    
    public void SetMasterVolume(float volumeValue)
    {
        if (_isMuted) 
            return;
        
        if (volumeValue <= VolumeEpsilon)
        {
            _masterMixerGroup.audioMixer.SetFloat(MasterVolumeParam, MinVolumeDb);
            return;
        }
        
        float volumeDb = Mathf.Log10(volumeValue) * DbMultiplier;
        _masterMixerGroup.audioMixer.SetFloat(MasterVolumeParam, volumeDb);
    }
    
    public void ToggleMute(bool isMuted)
    {
        _isMuted = isMuted;
        
        if (isMuted)
        {
            AudioListener.pause = true;
            AudioListener.volume = MutedVolume;
        }
        else
        {
            AudioListener.pause = false;
            AudioListener.volume = UnmutedVolume;
        }
        
        MuteStateChanged?.Invoke(isMuted);
    }
    
    public void PlaySound(AudioSource audioSource, AudioClip audioClip)
    {
        if (_isMuted) 
            return;
        
        if (audioSource == null || audioClip == null) 
            return;
            
        audioSource.clip = audioClip;
        audioSource.Play();
    }
}