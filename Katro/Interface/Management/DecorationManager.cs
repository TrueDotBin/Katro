using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.Resources;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages special images used as decorations (e.g., shadows)
    /// </summary>
    public static class DecorationManager
    {
        /// <summary>
        /// The image of a shadow.
        /// </summary>
        public static Png Shadow { get; private set; }

        private static bool _hasLoaded;

        /// <summary>
        /// Loads all decorations.
        /// </summary>
        public static void Load()
        {
            if (_hasLoaded)
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Decorations.Shadow.png",
                typeof(Kernel).Assembly, out var shadowBytes))
                return;

            Shadow = new(shadowBytes);

            _hasLoaded = true;
        }
    }
}
