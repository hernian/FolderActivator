using System.Diagnostics;
using System.Runtime.InteropServices;
using Shell32.Interop;
using SHDocVw;

namespace FolderActivator
{
    public record WndFolderPair(IntPtr HWhd, string Folder);

    public class FolderActivator
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9;
        
        public static bool EqualsFolderName(string folder1, string folder2)
        {
            return string.Equals(folder1, folder2, StringComparison.OrdinalIgnoreCase);
        }

        private readonly ShellClass _shell = new ShellClass();

        public FolderActivator()
        {

        }

        public IEnumerable<string> Folders()
        {
            return this.WndFolderPairs().Select(wf => wf.Folder);
        }

        public void Activate(string folder)
        {
            var hWndFolder = this.WndFolderPairs()
                .FirstOrDefault(wf => EqualsFolderName(wf.Folder, folder))
                ?.HWhd
                ?? IntPtr.Zero;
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
                    Arguments = folder,
                    UseShellExecute = true,
                };
                Process.Start(psi);
            }
        }

        private IEnumerable<WndFolderPair> WndFolderPairs()
        {
            var result = new List<WndFolderPair>();
            var windows = (IShellWindows)_shell.Windows();
            for (int i = 0; i < windows.Count; i++)
            {
                try
                {
                    var win = windows.Item(i);
                    if (win == null || win!.Document == null)
                    {
                        continue;
                    }
                    string path = win!.Document.Folder.Self.Path;
                    if (!path.StartsWith("::{")) {
                        result.Add(new WndFolderPair((IntPtr)win.HWND, path));
                    }
                }
                catch { }
            }
            return result;
        }
    }
}
