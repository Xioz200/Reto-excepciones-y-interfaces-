namespace RetoInterfaces;

/// <summary>
/// Define las operaciones que debe ofrecer un reproductor multimedia.
/// </summary>
public interface IMediaPlayer
{
    void Play();
    void Pause();
    void Stop();
    string GetCurrentTrack();
}
