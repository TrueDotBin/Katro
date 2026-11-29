using Katro.Enums.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Shell.Commands
{
    /// <summary>
    /// A command that can be executed with arguments.
    /// </summary>
    public abstract class Command
    {
        /// <summary>
        /// The name of this command.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// What this command does.
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// How this command should be used.
        /// </summary>
        public abstract string Usage { get; }

        /// <summary>
        /// The group that this command belongs in.
        /// </summary>
        public abstract CommandCategory Category { get; }

        /// <summary>
        /// Whether this command requires superuser privileges.
        /// </summary>
        public virtual bool RequiresSuperuser { get; } = false;

        /// <summary>
        /// Executes the command.
        /// </summary>
        /// <param name="ctx">The context that was generated for this command.</param>
        /// <returns>The command's return code.</returns>
        public abstract int Execute(CommandContext ctx);
    }
}
