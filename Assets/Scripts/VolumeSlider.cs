using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    private const float MinDB = -80f;
    private const float MultiplierDB = 20f;
    private const float MinVolumeThreshold = 0.001f;
    
    [SerializeField] private Slider _slider;
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private string _mixerParameter;
    [SerializeField] private float _defaultVolume = 0.8f;
    
    private void OnEnable()
    {
        if (_slider == null)
            return;
        
        if (_audioMixer == null)
            return;
        
        if (string.IsNullOrEmpty(_mixerParameter))
            return;
        
        _slider.onValueChanged.AddListener(OnSliderValueChanged);
        _slider.value = _defaultVolume;
        ApplyVolumeToMixer(_defaultVolume);
    }
    
    private void OnDisable()
    {
        if (_slider != null)
            _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }
    
    private void OnSliderValueChanged(float volumeValue)
    {
        ApplyVolumeToMixer(volumeValue);
    }
    
    private void ApplyVolumeToMixer(float volumeValue)
    {
        if (volumeValue <= MinVolumeThreshold)
        {
            _audioMixer.SetFloat(_mixerParameter, MinDB);
            return;
        }
        
        float volumeInDecibels = Mathf.Log10(volumeValue) * MultiplierDB;
        _audioMixer.SetFloat(_mixerParameter, volumeInDecibels);
    }
}