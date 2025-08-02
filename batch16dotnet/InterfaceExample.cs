using batch16dotnet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batch16dotnet
{
    internal interface IPlayable
    {

        void Play();

    }

    public class VideoPlayer : IPlayable
    {
        public void Play()
        {
            Console.WriteLine("Playing video...");
        }
    }

    // Implement the IPlayable interface in the MusicPlayer class
    public class MusicPlayer : IPlayable
    {
        public void Play()
        {
            Console.WriteLine("Playing music...");
        }
    }


    internal interface InterfaceExample
    {
        static void Main()
        {
             // Main method

            IPlayable videoPlayer = new VideoPlayer();
            IPlayable musicPlayer = new MusicPlayer();

            videoPlayer.Play(); 
            musicPlayer.Play(); 

        }

    }
}
