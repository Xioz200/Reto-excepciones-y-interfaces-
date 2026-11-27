using RetoInterfaces;

Console.WriteLine("=== RETO INTERFACES: REPRODUCTOR DE MÚSICA ===");

IMediaPlayer player = new MusicPlayer();

// Secuencia de pruebas solicitada: carga, reproducción, pausa y detención.
MusicPlayer musicPlayer = (MusicPlayer)player;
musicPlayer.LoadTrack("Bohemian Rhapsody");
player.Play();
player.Pause();

Console.WriteLine($"Pista actual: {player.GetCurrentTrack()}");

player.Stop();
Console.WriteLine($"Pista actual después de detener: {player.GetCurrentTrack()}");

// Comprobamos que se puede cargar y reproducir otra pista.
musicPlayer.LoadTrack("Imagine");
player.Play();

Console.WriteLine("\nPruebas del reproductor finalizadas.");
