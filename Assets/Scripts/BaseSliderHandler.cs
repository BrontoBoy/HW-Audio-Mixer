using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public abstract class BaseSliderHandler : MonoBehaviour
{
    [SerializeField] protected Slider _slider;
    
    protected abstract float GetCurrentVolume();
    protected abstract void SetVolume(float volumeValue);
    
    private void OnEnable()
    {
        if (_slider == null)
        {
            return;
        }
        
        _slider.onValueChanged.AddListener(OnSliderChanged);
        float currentVolume = GetCurrentVolume();
        _slider.SetValueWithoutNotify(currentVolume);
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
        
        if (Audio.Instance != null)
        {
            Audio.Instance.MuteStateChanged += OnMuteStateChanged;
            
            UpdateSliderState(Audio.Instance.IsMuted);
        }
        else
        {
            UpdateSliderState(false);
        }
    }
    
    private void OnDisable()
    {
        if (_slider != null)
        {
            _slider.onValueChanged.RemoveListener(OnSliderChanged);
        }
        
        if (Audio.Instance != null)
        {
            Audio.Instance.MuteStateChanged -= OnMuteStateChanged;
        }
        
        StopAllCoroutines();
    }
    
    private void OnSliderChanged(float volumeValue)
    {
        if (Audio.Instance == null) 
            return;
        
        if (Audio.Instance.IsMuted)
        {
            float currentVolume = GetCurrentVolume();
            _slider.SetValueWithoutNotify(currentVolume);
            
            return;
        }

        SetVolume(volumeValue);
    }
    
    private void OnMuteStateChanged(bool isMuted)
    {
        UpdateSliderState(isMuted);
    }

    private void UpdateSliderState(bool isMuted)
    {
        if (_slider == null) 
            return;
        
        _slider.interactable = !isMuted;
    }
}