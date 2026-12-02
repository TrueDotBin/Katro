using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Apps;
using Katro.Interface.Controls;
using Katro.Interface.Windows;
using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.Resources;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages the desktop environment's icons.
    /// </summary>
    public static class IconManager
    {
        private static bool _hasLoaded;

        /// <summary>
        /// The shutdown icon.
        /// </summary>
        public static Png Shutdown { get; private set; }

        /// <summary>
        /// The close icon.
        /// </summary>
        public static Png Close { get; private set; }

        /// <summary>
        /// The reboot icon.
        /// </summary>
        public static Png Reboot { get; private set; }

        /// <summary>
        /// The file icon.
        /// </summary>
        public static Png File { get; private set; }

        /// <summary>
        /// The folder icon.
        /// </summary>
        public static Png Folder { get; private set; }

        /// <summary>
        /// The icon for the information app.
        /// </summary>
        public static Png InfoApp { get; private set; }

        /// <summary>
        /// Loads all the icons.
        /// </summary>
        public static void Load()
        {
            if (_hasLoaded)
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Icons.Shutdown.png",
                typeof(Kernel).Assembly, out var shutdownIconBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Icons.Reboot.png",
                typeof(Kernel).Assembly, out var rebootIconBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Icons.Close.png",
                typeof(Kernel).Assembly, out var closeIconBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Icons.File.png",
                typeof(Kernel).Assembly, out var fileIconBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Icons.Folder.png",
                typeof(Kernel).Assembly, out var folderIconBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Icons.InformationApp.png",
                typeof(Kernel).Assembly, out var infoAppIconBytes))
                return;

            Shutdown = new(shutdownIconBytes);
            Reboot = new(rebootIconBytes);
            InfoApp = new(infoAppIconBytes);
            File = new(fileIconBytes);
            Folder = new(folderIconBytes);
            Close = new(closeIconBytes);

            _hasLoaded = true;
        }
    }
}
