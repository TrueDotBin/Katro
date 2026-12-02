using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Enums.Interface;
using Katro.Shell.Commands.System;
using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.Resources;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages the mouse cursor.
    /// </summary>
    public static class CursorManager
    {
        /// <summary>
        /// The image used for the default cursor.
        /// </summary>
        public static Png Arrow { get; set; }

        /// <summary>
        /// The image used when hovering over an interactive control.
        /// </summary>
        public static Png Hand { get; set; }

        /// <summary>
        /// The image used when hovering over editable text.
        /// </summary>
        public static Png Text { get; set; }

        /// <summary>
        /// The image that should be shown.
        /// </summary>
        public static MouseCursorState State { get; set; } = MouseCursorState.Arrow;

        /// <summary>
        /// Whether the cursor should be drawn.
        /// </summary>
        public static bool Visible { get; set; } = true;
        
        private static bool _hasLoaded;

        /// <summary>
        /// Loads the cursor.
        /// </summary>
        public static void Load()
        {
            if (_hasLoaded)
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Cursors.Arrow.png",
                typeof(Kernel).Assembly, out var arrowCursorBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Cursors.Hand.png",
                typeof(Kernel).Assembly, out var handCursorBytes))
                return;

            if (!EmbeddedResourceLoader.TryLoadResource("Katro.Resources.Images.Cursors.Text.png",
                typeof(Kernel).Assembly, out var textCursorBytes))
                return;

            Arrow = new(arrowCursorBytes);
            Hand = new(handCursorBytes);
            Text = new(textCursorBytes);

            _hasLoaded = true;
        }

        private static Image GetCursorImage()
        {
            return State switch
            {
                MouseCursorState.Arrow => Arrow,
                MouseCursorState.Hand => Hand,
                MouseCursorState.Text => Text,
                _ => throw new InvalidOperationException($"Cannot find cursor for state {State}")
            };
        }

        /// <summary>
        /// Draws the cursor.
        /// </summary>
        public static void Draw(Canvas canvas)
        {
            if (!Visible)
                return;

            var mouseX = MouseManager.X;
            var mouseY = MouseManager.Y;

            var image = GetCursorImage();
            canvas.DrawImage(image, mouseX, mouseY);
        }
    }
}
