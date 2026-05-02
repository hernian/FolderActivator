using System.Diagnostics;
using System.Runtime.InteropServices;
using Shell32.Interop;
using SHDocVw;

namespace FolderActivator
{
    public static class FolderActivator
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9;
        

        public static void Activate(string path, FolderList folderList)
        {
            var hWndFolder = folderList.FindWindow(path);
            if (hWndFolder != IntPtr.Zero)
            {
                ShowWindow(hWndFolder, SW_RESTORE);
                SetForegroundWindow(hWndFolder);
            }
            else
            {
                var psi = new ProcessStartInfo()
                {
                    FileName = "explorer.exe",
                    Arguments = path,
                    UseShellExecute = true,
                };
                Process.Start(psi);
            }
        }

        public static void OpenExplorer()
        {
            var psi = new ProcessStartInfo()
            {
                FileName = "explorer.exe",
                UseShellExecute = true,
            };
            Process.Start(psi);
        }
    }
}
