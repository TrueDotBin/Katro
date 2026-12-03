using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Controls;
using Katro.Interface.Management;
using Katro.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Icons
{
    /// <summary>
    /// Manages the desktop icons.
    /// </summary>
    public static class DesktopIconManager
    {
        private static GridPanel _desktopGrid;
        private const int IconSize = 64;

        /// <summary>
        /// Loads the desktop icons from the current user's desktop directory.
        /// </summary>
        public static void Load(int screenWidth)
        {
            var desktopDir = UserManager.CurrentUser.ExtraDirs[Enums.Users.UserFolder.Desktop];

            if (!Directory.Exists(desktopDir))
                return;

            _desktopGrid = new()
            {
                CellWidth = IconSize,
                CellHeight = IconSize,
                Spacing = 5
            };

            var columns = screenWidth / IconSize;
            _desktopGrid.Columns = columns;

            if (!Directory.Exists(desktopDir))
                return;

            var info = new DirectoryInfo(desktopDir);

            foreach (var item in info.EnumerateFileSystemInfos())
            {
                var name = item.Name;
                var image = IconManager.File;

                if (item is DirectoryInfo)
                    image = IconManager.Folder;

                var icon = new LabeledImageBox(image, IconSize, IconSize, text: name, font: FontManager.Inter);
                _desktopGrid.AddControl(icon);
            }
        }

        /// <summary>
        /// Updates the desktop grid.
        /// </summary>
        public static void Update(int x = 10, int y = 10)
            => _desktopGrid.Update(x, y);

        /// <summary>
        /// Draws the desktop grid.
        /// </summary>
        public static void Draw(Canvas canvas, int x = 10, int y = 10)
            => _desktopGrid.Draw(canvas, x, y);
    }
}
