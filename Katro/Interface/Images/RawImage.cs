using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Katro.Interface.Images
{
    /// <summary>
    /// An image constructed from raw ARGB pixels.
    /// </summary>
    public sealed class RawImage : Image
    {
        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_RawData")]
        private static extern void SetRawData(Image image, int[] data);

        public RawImage(int width, int height, int[] data, ColorDepth depth) : base(width, height, depth)
        {
            SetRawData(this, (int[])data.Clone());
        }
    }
}
