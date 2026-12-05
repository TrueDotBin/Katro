using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.Resources;

namespace Katro.Audio
{
    /// <summary>
    /// Manages Katro's sound effects.
    /// </summary>
    public static class SoundManager
    {
        /// <summary>
        /// Katro's startup sound.
        /// </summary>
        public static byte[] Startup { get; private set; }

        /// <summary>
        /// Katro's shutdown sound.
        /// </summary>
        public static byte[] Shutdown { get; private set; }

        private static bool _hasLoaded;

        public static void Load()
        {
            if (_hasLoaded)
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Audio.Startup.wav",
                typeof(Kernel).Assembly, out var startupBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Audio.Shutdown.wav",
                typeof(Kernel).Assembly, out var shutdownBytes))
                return;

            Startup = startupBytes;
            Shutdown = shutdownBytes;

            _hasLoaded = true;
        }
    }
}
