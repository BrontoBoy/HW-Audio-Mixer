using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MuteButtonHandler : MonoBehaviour
{
    [SerializeField] private Button _muteButton;
    
    private void OnEnable()
    {
        if (_muteButton == null)
        {
            return;
        }
        
        _muteButton.onClick.AddListener(OnMuteButtonClick);
        StartCoroutine(SubscribeToAudioWithDelay());
    }
    
    private IEnumerator SubscribeToAudioWithDelay()
    {
        int maxAttempts = 30;
        int attempts = 0;
        
        while (Audio.Instance == null && attempts < maxAttempts)
        {
            yield return null;
            attempts++;
        }
    }
    
    private void OnDisable()
    {
        if (_muteButton != null)
        {
            _muteButton.onClick.RemoveListener(OnMuteButtonClick);
        }
        
        StopAllCoroutines();
    }
    
    private void OnMuteButtonClick()
    {
        if (Audio.Instance == null)
        {
            return;
        }
        
        bool currentMuteState = Audio.Instance.IsMuted;
        bool newMuteState = !currentMuteState;
        
        Audio.Instance.ToggleMute(newMuteState);
    }
}