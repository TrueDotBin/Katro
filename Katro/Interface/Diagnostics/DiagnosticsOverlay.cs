using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Katro.Constants.Interface;
using Katro.Extensions;
using Katro.Interface.Input;
using Katro.Interface.Localization;
using Katro.Interface.Management;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using System.Diagnostics;
using System.Drawing;

namespace Katro.Interface.Diagnostics
{
    /// <summary>
    /// The overlay that displays the current frame rate, memory usage, etc.
    /// </summary>
    public class DiagnosticsOverlay(Canvas canvas)
    {
        /// <summary>
        /// The current frame rate, i.e. how many frames were rendered in a second (measured in FPS)
        /// </summary>
        public double FrameRate { get; private set; }

        /// <summary>
        /// How long the current frame took to render.
        /// </summary>
        public double FrameTime { get; private set; }

        /// <summary>
        /// The canvas that the overlay should be drawn on.
        /// </summary>
        public Canvas Canvas { get; } = canvas;

        private readonly Stopwatch _frameTimer = Stopwatch.StartNew();
        private const int Margin = 5;
        private bool _visible;

        /// <summary>
        /// Updates the information.
        /// </summary>
        public void Update()
        {
            if (KeyboardPressManager.Pressed(Key.F3))
                _visible = !_visible;

            FrameTime = _frameTimer.Elapsed.TotalMilliseconds;
            _frameTimer.Restart();

            if (FrameTime > 0)
                FrameRate = 1000.0 / FrameTime;
        }

        /// <summary>
        /// Displays the information.
        /// </summary>
        public void Draw()
        {
            if (!_visible)
                return;

            string[] infos =
            [
                $"{Translator.T(TranslationKeys.DiagnosticsOverlay.RenderingSection)}:",
                $"  {Translator.T(TranslationKeys.DiagnosticsOverlay.FrameRateLabel, FrameRate)}",
                $"  {Translator.T(TranslationKeys.DiagnosticsOverlay.FrameTimeLabel, FrameTime)}",
                "",
                $"{Translator.T(TranslationKeys.DiagnosticsOverlay.MemorySection)}:",
                $"  {Translator.T(TranslationKeys.DiagnosticsOverlay.TotalFreedLabel, MemoryDiagnostics.TotalObjectsFreed)}",
                $"  {Translator.T(TranslationKeys.DiagnosticsOverlay.TotalCollectionsLabel, MemoryDiagnostics.TotalCollections)}",
                "",
                $"{Translator.T(TranslationKeys.DiagnosticsOverlay.WindowManagerSection)}:",
                $"  {Translator.T(TranslationKeys.DiagnosticsOverlay.WindowsOpenLabel, WindowManager.GetWindows().Count)}",
                "",
                $"{Translator.T(TranslationKeys.DiagnosticsOverlay.ProcessingSection)}:",
                $"  {Translator.T(TranslationKeys.DiagnosticsOverlay.TotalProcessesLabel, ProcessManager.Processes.Count)}"
            ];

            const int Size = FontSizes.Normal;
            const int Spacing = 5;

            var totalHeight = 0;
            var totalWidth = 0;

            foreach (var info in infos)
            {
                var (width, height) = FontManager.Measure(info, FontManager.Inter, Fonts.FontWeight.Regular, Size);

                totalHeight += height + Spacing;
                totalWidth = Math.Max(totalWidth, width);
            }

            const int Padding = 10;

            var y = Canvas.Height - Margin - totalHeight - (Padding * 2);

            Canvas.DrawFilledRoundedRectangle(
                Color.FromArgb(200, 0, 0, 0),
                Margin,
                y,
                totalWidth + Padding * 2,
                totalHeight + Padding * 2,
                Radii.DiagnosticsOverlay
            );

            var textY = y + Padding;

            foreach (var info in infos)
            {
                FontManager.DrawString(Canvas, FontManager.Inter, info, Fonts.FontWeight.Regular, Color.White,
                    Size, Margin * 2, textY);

                var height = FontManager.Measure(info, FontManager.Inter, Fonts.FontWeight.Regular, Size).Height;
                textY += height + Spacing;
            }
        }
    }
}
