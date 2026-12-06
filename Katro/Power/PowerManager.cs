using Katro.Audio;
using Katro.Output;
using Katro.Services;

namespace Katro.Power
{
    /// <summary>
    /// Safely shuts down/reboots the system.
    /// </summary>
    public static class PowerManager
    {
        private static void Cleanup()
        {
            Terminal.WriteLine("See you next time!");
            SoundPlayer.Play(SoundManager.Shutdown, out var _);

            ServiceHost.StopAll();
        }

        /// <summary>
        /// Turns off the device.
        /// </summary>
        public static void Shutdown()
        {
            Cleanup();
            Cosmos.Kernel.System.Power.Shutdown();
        }

        /// <summary>
        /// Turns off the device, and then turns it back on.
        /// </summary>
        public static void Reboot()
        {
            Cleanup();
            Cosmos.Kernel.System.Power.Reboot();
        }
    }
}
