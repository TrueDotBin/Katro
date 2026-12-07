namespace Katro.Interface.Processing
{
    /// <summary>
    /// Manages all processes.
    /// </summary>
    public static class ProcessManager
    {
        private static readonly List<Process> _processes = [];

        /// <summary>
        /// The list of all currently running processes.
        /// </summary>
        public static IReadOnlyList<Process> Processes => _processes.ToList().AsReadOnly();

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
        /// Stops a process.
        /// </summary>
        /// <remarks>
        /// If you want to forcefully terminate a process, use <see cref="Terminate(Process)"/>
        /// </remarks>
        public static void Stop(Process proc)
        {
            if (!_processes.Contains(proc))
                return;

            proc.State = ProcessState.Exited;
            proc.OnExiting();

            // once this process has done its "OnExiting" stuff, we can remove it
            Terminate(proc);
        }

        /// <summary>
        /// Terminates a process.
        /// </summary>
        public static void Terminate(Process proc)
            => _processes.Remove(proc);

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

        /// <summary>
        /// Stops a process by its ID.
        /// </summary>
        /// <remarks>
        /// If you want to forcefully terminate a process, use <see cref="Terminate(int)"/>
        /// </remarks>
        public static void Stop(int id)
        {
            var proc = GetById(id);

            if (proc is null)
                return;

            Stop(proc);
        }
    }
}
