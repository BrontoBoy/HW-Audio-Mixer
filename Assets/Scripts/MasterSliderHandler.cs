public class MasterSliderHandler : BaseSliderHandler
{
    protected override float GetCurrentVolume()
    {
        return Audio.DefaultVolumeValue;
    }
    
    protected override void SetVolume(float volumeValue)
    {
        Audio.Instance?.SetMasterVolume(volumeValue);
    }
}