namespace Katro.Interface.Controls
{
    /// <summary>
    /// A control that takes up space on a layout control.
    /// </summary>
    public sealed class Spacer : UIControl
    {
        public Spacer(int spacing = 10)
        {
            Width = spacing;
            Height = spacing;
        }
    }
}
