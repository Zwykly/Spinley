using System;
using OwnaudioNET;
using OwnaudioNET.Mixing;
using OwnaudioNET.Sources;

namespace Spinley
{
    class Program
    {
        static AudioMixer mixer;

        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            await StartAudioEngine();

            PlaySong("song.mp3");
            PlaySong("song2.mp3");

            mixer.Dispose();
            await OwnaudioNet.ShutdownAsync();
        }

        static async Task StartAudioEngine()
        {
            await OwnaudioNet.InitializeAsync();

            OwnaudioNet.Start();

            mixer = new AudioMixer(OwnaudioNet.Engine!.UnderlyingEngine);
            mixer.Start();
        }

        static void PlaySong(string songFilename)
        {
            var track = new FileSource(songFilename);
            mixer.AddSource(track);

            Console.WriteLine("Playing "+ songFilename + ". Press Enter to stop.");
            Console.ReadLine();

            track.Dispose();
        }
    }
}
