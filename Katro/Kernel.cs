using Katro.FileSystem;
using Katro.Output;
using Katro.Services;
using Katro.Services.Core;
using Katro.Shell;
using Katro.Users;
using TrueDotBin.CosmosUtils;
using Sys = Cosmos.Kernel.System;

using Org.BouncyCastle.Crypto.Digests;
using Katro.Interface.Management;
using Katro.Audio;

namespace Katro
{
    /// <summary>
    /// Main kernel class.
    /// </summary>
    public class Kernel : Sys.Kernel
    {
        private KatroShell _shell;

        protected override void BeforeRun()
        {
            SoundManager.Load();

            Defaults.DefaultOutputFormat = new()
            {
                ShowSource = true
            };

            ServiceHost.StartAll
            (
                new ConsoleFontService(),
                new NetworkService(),
                new FileSystemService(),
                new UserService(),
                new ConfigService()
            );

            Terminal.AskForUser();

            _shell = new KatroShell
            {
                CurrentDirectory = UserManager.CurrentUser.HomeDirectory
            };

            _shell.Initialize();

            SoundPlayer.Play(SoundManager.Startup, out var _, true);
        }

        protected override void Run()
        {
            try
            {
                if (DesktopManager.IsRunning)
                {
                    DesktopManager.Update();
                    DesktopManager.Draw();
                }
                else
                {
                    _shell.Run();
                }
            }
            catch (Exception ex)
            {
                Terminal.CSharpException(ex);
            }
        }

        protected override void AfterRun()
        {
            ServiceHost.StopAll();
        }
    }
}
