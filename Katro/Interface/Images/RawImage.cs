using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Images
{
    /// <summary>
    /// An image constructed from raw ARGB pixels.
    /// </summary>
    public sealed class RawImage : Image
    {
        public RawImage(int width, int height, int[] data, ColorDepth depth) : base(width, height, depth)
        {
            // i dont want to suffer with reflection workarounds just for this bullshit to work but i have to

            var property = typeof(Image).GetProperty(nameof(Image.RawData));
            property!.SetValue(this, (int[])data.Clone());
        }
    }
}
