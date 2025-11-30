using UnityEngine;
using UnityEngine.Audio;

public class AudioHandler : MonoBehaviour
{
    private const string AudioMaster = "MasterVolume";  
    private const string AudioBackground = "BackgroundVolume";
    private const string AudioKnifeStab = "KnifeStabVolume";
    private const string AudioSwordAttack = "SwordAttackVolume";
    private const string AudioIronSong = "IronSongVolume";
    private const float MinVolumeValue = 0.0001f;
    private const float MaxVolumeValue = 1f;
    private const float DecibelMultiplier = 20f;
    private const float MutedVolumeDB = -80f;
    
    [SerializeField] private AudioMixerGroup _mixer;
   
    private float _savedMasterVolume = 0f;
    private bool _isMuted = false;
    
    public void ToggleSound()
    {
        _isMuted = !_isMuted;
        
        if (_isMuted == false)
        {
            _mixer.audioMixer.SetFloat(AudioMaster, _savedMasterVolume);     
            _isMuted = false;                                                 
        }
        else
        {
            _mixer.audioMixer.GetFloat(AudioMaster, out _savedMasterVolume);   
            _mixer.audioMixer.SetFloat(AudioMaster, MutedVolumeDB);       
            _isMuted = true;  
        }
    }
    
    public void ChangeVolume(float volumeValue)
    {
        float volumeDB = ConvertToDecibels(volumeValue);
        _mixer.audioMixer.SetFloat(AudioBackground, volumeDB);
    }
    
    public void ChangeSoundsVolume(float volumeValue)
    {    
        float volumeDB = ConvertToDecibels(volumeValue);
        _mixer.audioMixer.SetFloat(AudioKnifeStab, volumeDB);
        _mixer.audioMixer.SetFloat(AudioSwordAttack, volumeDB);           
        _mixer.audioMixer.SetFloat(AudioIronSong, volumeDB);
    }    
    
    public void ChangeMasterVolume(float volumeValue)                                                  
    {    
        float volumeDB = ConvertToDecibels(volumeValue);
        _mixer.audioMixer.SetFloat(AudioMaster, volumeDB);
        
        if (_isMuted == false)
            _savedMasterVolume = volumeDB;
    }
    
    private float ConvertToDecibels(float volumeValue)
    {
        volumeValue = Mathf.Clamp(volumeValue, MinVolumeValue, MaxVolumeValue);
        
        return Mathf.Log10(volumeValue) * DecibelMultiplier;
    }
}