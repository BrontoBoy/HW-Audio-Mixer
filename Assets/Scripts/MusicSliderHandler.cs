public class MusicSliderHandler : BaseSliderHandler
{
    protected override float GetCurrentVolume()
    {
        return Audio.DefaultVolumeValue;
    }
    
    protected override void SetVolume(float volumeValue)
    {
        Audio.Instance?.SetMusicVolume(volumeValue);
    }
}