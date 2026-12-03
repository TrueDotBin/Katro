using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.Graphics;
using Katro.Constants.Shell;
using Katro.Enums.Commands;
using Katro.Interface.Management;
using Katro.Output;

namespace Katro.Shell.Commands.Graphics
{
    /// <summary>
    /// Starts the desktop environment.
    /// </summary>
    public sealed class StartDesktop : Command
    {
        /// <inheritdoc/>
        public override string Name { get; } = "startdesktop";

        /// <inheritdoc/>
        public override string Description { get; } = "Starts the desktop environment.";

        /// <inheritdoc/>
        public override string Usage { get; } = "startdesktop";

        /// <inheritdoc/>
        public override CommandCategory Category { get; } = CommandCategory.Graphics;

        /// <inheritdoc/>
        public override int Execute(CommandContext ctx)
        {
            if (DesktopManager.IsRunning)
            {
                Terminal.WriteLine("Desktop is already running!");
                return CommandReturnCode.GeneralFailure;
            }

            Terminal.WriteLine("Starting the desktop...");
            DesktopManager.Initialize();
            return CommandReturnCode.Success;
        }
    }
}
