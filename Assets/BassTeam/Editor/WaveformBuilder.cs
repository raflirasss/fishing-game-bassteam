using UnityEngine;

namespace BassTeam.Editor
{
    /// <summary>Turns a voice note into bar heights while importing, so the game never has to.</summary>
    public static class WaveformBuilder
    {
        public static float[] Build(AudioClip clip)
        {
            clip.LoadAudioData();
            var samples = new float[clip.samples * clip.channels];
            clip.GetData(samples, 0);
            return Build(samples, Waveform.BarCount);
        }

        /// <summary>Average loudness per bar, scaled so the loudest bar is 1.</summary>
        public static float[] Build(float[] samples, int barCount)
        {
            var bars = new float[barCount];
            float loudest = 0f;
            for (int bar = 0; bar < barCount; bar++)
            {
                int first = (int)((long)samples.Length * bar / barCount);
                int end = (int)((long)samples.Length * (bar + 1) / barCount);
                double sum = 0;
                for (int i = first; i < end; i++)
                {
                    sum += samples[i] * samples[i];
                }

                bars[bar] = end > first ? Mathf.Sqrt((float)(sum / (end - first))) : 0f;
                loudest = Mathf.Max(loudest, bars[bar]);
            }

            for (int bar = 0; bar < barCount && loudest > 0f; bar++)
            {
                bars[bar] /= loudest;
            }

            return bars;
        }
    }
}
