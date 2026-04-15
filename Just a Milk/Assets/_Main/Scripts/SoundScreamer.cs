using UnityEngine;

public class SoundScreamer : Screamer
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private float _volumeMultiplier;

    public override void Initialize()
    {
        base.Initialize();

        _audioSource.volume *= _volumeMultiplier;
    }

    protected override void Activate() => _audioSource.PlayOneShot(_audioClip);
}