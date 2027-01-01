using System;
using OwnaudioNET;
using OwnaudioNET.Mixing;
using OwnaudioNET.Sources;

namespace Spinley
{
    class Program
    {
        static AudioMixer mixer;

        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            StartAudioEngine();
            Thread.Sleep(2000);
            PlaySong("song.mp3");

        }

        static async void StartAudioEngine()
        {
            await OwnaudioNet.InitializeAsync();

            OwnaudioNet.Start();

            mixer = new AudioMixer(OwnaudioNet.Engine!.UnderlyingEngine);
            mixer.Start();
        }

        static async void PlaySong(string songFilename)
        {
            var track = new FileSource(songFilename);
            mixer.AddSource(track);

            Console.WriteLine("Playing. Press Enter to stop.");
            Console.ReadLine();

            mixer.Dispose();
            track.Dispose();
            await OwnaudioNet.ShutdownAsync();
        }
    }
}
