using Cosmos.Kernel.System.Graphics;
using Katro.Interface.Processing;
using Katro.Interface.Windows;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Management
{
    /// <summary>
    /// Manages all processes.
    /// </summary>
    public static class ProcessManager
    {
        private static List<Process> _processes = [];

        /// <summary>
        /// The list of all currently running processes.
        /// </summary>
        public static IReadOnlyList<Process> Processes => _processes.AsReadOnly();

        /// <summary>
        /// Starts a new process.
        /// </summary>
        public static void Start(Process proc)
        {
            proc.Id = _processes.Count;
            proc.State = ProcessState.Running;
            _processes.Add(proc);
        }

        /// <summary>
        /// Updates all processes.
        /// </summary>
        public static void Update()
        {
            foreach (var proc in _processes.ToList())
            {
                if (proc.State != ProcessState.Running)
                    continue;

                proc.Update();
            }
        }

        /// <summary>
        /// Gets a process by its ID.
        /// </summary>
        public static Process? GetById(int id)
            => _processes.FirstOrDefault(p => p.Id == id);

        /// <summary>
        /// Terminates a process.
        /// </summary>
        public static void Terminate(Process proc)
        {
            proc.State = ProcessState.Exited;

            if (proc.Window is not null)
                WindowManager.Windows.Remove(proc.Window);
        }

        /// <summary>
        /// Terminates a process by its ID.
        /// </summary>
        public static void Terminate(int id)
        {
            var proc = GetById(id);

            if (proc is null)
                return;

            Terminate(proc);
        }
    }
}
