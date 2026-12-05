using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.Logging;
using TrueDotBin.CosmosUtils.Resources;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages Katro's available wallpapers.
    /// </summary>
    public static class WallpaperManager
    {
        /// <summary>
        /// The default gray wallpaper for Katro.
        /// </summary>
        public static Png KatroGray { get; private set; }

        /// <summary>
        /// The default blue wallpaper for Katro.
        /// </summary>
        public static Png KatroBlue { get; private set; }

        /// <summary>
        /// The current wallpaper.
        /// </summary>
        public static Png Current { get; set; }

        private static bool _hasLoaded;

        /// <summary>
        /// Loads all the resources.
        /// </summary>
        public static void Load()
        {
            if (_hasLoaded)
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Wallpapers.KatroGray.png",
                typeof(Kernel).Assembly, out var katroGrayBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Wallpapers.KatroBlue.png",
                typeof(Kernel).Assembly, out var katroBlueBytes))
                return;

            KatroGray = new(katroGrayBytes);
            KatroBlue = new(katroBlueBytes);
            Current = KatroBlue;

            _hasLoaded = true;
        }
    }
}
