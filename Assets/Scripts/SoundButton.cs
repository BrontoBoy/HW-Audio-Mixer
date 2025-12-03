using UnityEngine;
using UnityEngine.UI;

public class SoundButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private AudioClip _soundClip;
    [SerializeField] private AudioSource _audioSource;
    
    private void OnEnable()
    {
        if (_button == null)
            return;
        
        if (_audioSource == null)
            return;
        
        _button.onClick.AddListener(OnButtonClicked);
    }
    
    private void OnDisable()
    {
        if (_button != null)
            _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        if (_soundClip == null || _audioSource == null) 
            return;

        PlaySound();
    }
    
    
    private void PlaySound()
    {
        _audioSource.clip = _soundClip;
        _audioSource.Play();
    }
}