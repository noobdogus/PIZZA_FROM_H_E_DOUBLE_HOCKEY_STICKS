//this file is so I can control the % volume the intro.wav file plays so it's not too in your face

using NAudio.Wave;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public static class AudioManager
    {
        private static AudioFileReader? intro;
        private static IWavePlayer? output;

        //where the volume is altered
        private static float volume = 0.15f;

        public static void PlayIntro(string path)
        {
            Stop();

            // load the audio file
            intro = new AudioFileReader(path);
            intro.Volume = volume;

            // wrap the file in a loop stream so it plays indefinitely
            var loopStream = new LoopStream(intro);

            output = new WaveOutEvent();
            output.Init(loopStream);
            output.Play();
        }

        public static void Stop()
        {
            output?.Stop();
            output?.Dispose();

            intro?.Dispose();

            output = null;
            intro = null;
        }
    }
}
