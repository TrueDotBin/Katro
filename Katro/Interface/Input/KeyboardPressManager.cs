using Cosmos.Kernel.System.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Input
{
    /// <summary>
    /// Manages a keyboard key press.
    /// </summary>
    public static class KeyboardPressManager
    {
        private static HashSet<Key> _pressed = [];
        private static HashSet<Key> _current = [];
        private static HashSet<Key> _released = [];

        /// <summary>
        /// Whether the left/right Super keys were just pressed.
        /// </summary>
        /// <remarks>
        /// The Super key is often known as the Windows key (or Command on Mac)
        /// </remarks>
        public static bool Super
            => Pressed(Key.LWin) || Pressed(Key.RWin);

        /// <summary>
        /// Whether the left/right Shift keys are being held.
        /// </summary>
        public static bool Shift
            => Held(Key.LShift) || Held(Key.RShift);

        /// <summary>
        /// Whether the left/right Control keys are being held.
        /// </summary>
        public static bool Control
            => Held(Key.LCtrl) || Held(Key.RCtrl);

        /// <summary>
        /// Whether the left/right Alt keys are being held.
        /// </summary>
        public static bool Alt
            => Held(Key.LAlt) || Held(Key.RAlt);

        /// <summary>
        /// The list of key events.
        /// </summary>
        public static IReadOnlyList<KeyEvent> Events => _events;

        private static List<KeyEvent> _events = [];

        /// <summary>
        /// Updates the key buffer,
        /// </summary>
        public static void Update()
        {
            _events.Clear();
            _released.Clear();
            _current.Clear();
            _pressed.Clear();

            while (KeyboardManager.TryReadKey(out var key))
            {
                _events.Add(key);

                if (key.Type == KeyEvent.KeyEventType.Make)
                {
                    if (_current.Add(key.Key))
                        _pressed.Add(key.Key);
                }
                else if (key.Type == KeyEvent.KeyEventType.Break)
                {
                    if (_current.Remove(key.Key))
                        _released.Add(key.Key);
                }
            }
        }

        /// <summary>
        /// Whether the specified key is being held down.
        /// </summary>
        public static bool Held(Key key)
            => _current.Contains(key);

        /// <summary>
        /// Whether the specified key was just pressed.
        /// </summary>
        public static bool Pressed(Key key)
            => _pressed.Contains(key);

        /// <summary>
        /// Whether the specified key was just released.
        /// </summary>
        public static bool Released(Key key)
            => _released.Contains(key);
    }
}
