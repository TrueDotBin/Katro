using Cosmos.Kernel.System.Audio;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Katro.Audio
{
    /// <summary>
    /// Plays a sound file.
    /// </summary>
    public static class SoundPlayer
    {
        /// <summary>
        /// Plays the specified audio file by its raw data.
        /// </summary>
        /// <param name="data">The raw bytes of the audio file.</param>
        /// <param name="inBackground">Whether the sound should be played in the background.</param>
        public static bool Play(byte[] data, [NotNullWhen(true)] out AudioPlayback? playback, bool inBackground = false)
        {
            var audioStream = MemoryAudioStream.FromWave(data);

            if (!inBackground)
            {
                playback = null;
                return AudioManager.Play(audioStream);
            }

            return AudioManager.TryStartPlayback(audioStream, null, out playback);
        }

        /// <summary>
        /// Plays the specified audio file by its path.
        /// </summary>
        /// <param name="path">The path of the audio file.</param>
        /// <param name="inBackground">Whether the sound should be played in the background.</param>
        public static bool Play(string path, out AudioPlayback? playback, bool inBackground = false)
        {
            var data = File.ReadAllBytes(path);
            return Play(data, out playback, inBackground);
        }
    }
}
