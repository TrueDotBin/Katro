using System;
using System.Collections.Generic;
using System.Text;

namespace Katro.Interface.Apps
{
    /// <summary>
    /// Manages all the available apps, as well as any open ones.
    /// </summary>
    public static class AppManager
    {
        /// <summary>
        /// The list of all available apps.
        /// </summary>
        public static Dictionary<string, App> AvailableApps { get; set; } = [];

        /// <summary>
        /// Registers an app with the provided key.
        /// </summary>
        public static void Register(string key, App app)
        {
            if (AvailableApps.ContainsKey(key))
                return;

            AvailableApps[key] = app;
        }

        /// <summary>
        /// Gets an app using the provided key.
        /// </summary>
        public static bool TryGetApp(string key, out App? app)
            => AvailableApps.TryGetValue(key, out app);

        /// <summary>
        /// Launches an app by its key.
        /// </summary>
        public static bool Launch(string key)
        {
            if (!TryGetApp(key, out var app))
                return false;

            app?.Launch();
            return true;
        }
    }
}
