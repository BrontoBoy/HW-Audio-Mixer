using UnityEngine;
using UnityEngine.UI;

public class MuteButton : MonoBehaviour
{
    private const float MutedVolume = 0f;
    private const float UnmutedVolume = 1f;
    
    [SerializeField] private Button _muteButton;
    
    private bool _isMuted = false;
    
    private void OnEnable()
    {
        if (_muteButton == null)
            return;
        
        _muteButton.onClick.AddListener(OnMuteButtonClicked);
    }
    
    private void OnDisable()
    {
        if (_muteButton != null)
            _muteButton.onClick.RemoveListener(OnMuteButtonClicked);
    }
    
    private void OnMuteButtonClicked()
    {
        _isMuted = !_isMuted;
        
        if (_isMuted)
        {
            MuteSound();
        }
        else
        {
            UnmuteSound();
        }
    }
    
    private void MuteSound()
    {
        AudioListener.pause = true;
        AudioListener.volume = MutedVolume;
    }
    
    private void UnmuteSound()
    {
        AudioListener.pause = false;
        AudioListener.volume = UnmutedVolume; 
    }
}