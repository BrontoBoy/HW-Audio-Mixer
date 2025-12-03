public class SoundSliderHandler : BaseSliderHandler
{
    protected override float GetCurrentVolume()
    {
        return Audio.DefaultVolumeValue;
    }
    
    protected override void SetVolume(float volumeValue)
    {
        Audio.Instance?.SetSoundVolume(volumeValue);
    }
}