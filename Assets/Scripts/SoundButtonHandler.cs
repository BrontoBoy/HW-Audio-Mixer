using UnityEngine;
using UnityEngine.UI;

public class SoundButtonHandler : MonoBehaviour
{
    [SerializeField] private Button _knifeButton;
    [SerializeField] private Button _swordButton;
    [SerializeField] private Button _songButton;
    [SerializeField] private AudioClip _knifeSound;
    [SerializeField] private AudioClip _swordSound;
    [SerializeField] private AudioClip _songSound;
    [SerializeField] private AudioSource _soundAudioSource;
    
    private void OnEnable()
    {
        if (_knifeButton != null)
            _knifeButton.onClick.AddListener(PlayKnifeSound);
            
        if (_swordButton != null)
            _swordButton.onClick.AddListener(PlaySwordSound);
            
        if (_songButton != null)
            _songButton.onClick.AddListener(PlaySongSound);
    }
    
    private void OnDisable()
    {
        if (_knifeButton != null)
            _knifeButton.onClick.RemoveListener(PlayKnifeSound);
            
        if (_swordButton != null)
            _swordButton.onClick.RemoveListener(PlaySwordSound);
            
        if (_songButton != null)
            _songButton.onClick.RemoveListener(PlaySongSound);
    }
    
    private void PlayKnifeSound()
    {
        if (Audio.Instance?.IsMuted ?? false) 
            return;
        
        if (_knifeSound != null && _soundAudioSource != null)
            Audio.Instance?.PlaySound(_soundAudioSource, _knifeSound);
    }
    
    private void PlaySwordSound()
    {
        if (Audio.Instance?.IsMuted ?? false) 
            return;
        
        if (_swordSound != null && _soundAudioSource != null)
            Audio.Instance?.PlaySound(_soundAudioSource, _swordSound);
    }
    
    private void PlaySongSound()
    {
        if (Audio.Instance?.IsMuted ?? false) 
            return;
        
        if (_songSound != null && _soundAudioSource != null)
            Audio.Instance?.PlaySound(_soundAudioSource, _songSound);
    }
}