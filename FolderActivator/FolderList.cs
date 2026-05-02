using SHDocVw;
using Shell32.Interop;
using System.Diagnostics;
using System.Text.Json;

namespace FolderActivator
{
    public class Folder : IComparable
    {
        public readonly string Path;
        public readonly IReadOnlyList<string> Segments;
        public DateTime RecentUsed { get; private set; }
        public bool IsTouched => this.RecentUsed > DateTime.MinValue;

        public Folder(string path)
        {
            this.Path = path;
            this.Segments = path.Split(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
            this.RecentUsed = DateTime.MinValue;
        }
        public Folder(string path, DateTime recentUsed)
        {
            this.Path = path;
            this.Segments = path.Split(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
            this.RecentUsed = recentUsed;
        }

        public void Touch()
        {
            this.RecentUsed = DateTime.UtcNow;
        }

        public int CompareTo(object? other)
        {
            if (other == null || other is not Folder otherFolder)
            {
                return 1;
            }

            // 1. MRU時刻で比較
            // 値が大きい方が前になるように引数の順番を入れ替える
            var compDate = DateTime.Compare(otherFolder.RecentUsed, this.RecentUsed);
            if (compDate != 0)
            {
                return compDate;
            }

            // 
            var otherSegments = otherFolder.Segments;
            int minLength = Math.Min(this.Segments.Count, otherSegments.Count);
            for (int i = 0; i < minLength; i++)
            {
                int comparison = string.Compare(this.Segments[i], otherSegments[i], StringComparison.OrdinalIgnoreCase);
                if (comparison != 0)
                {
                    return comparison;
                }
            }
            return this.Segments.Count.CompareTo(otherSegments.Count);
        }
    }

    public class FolderList
    {
        private record WndPathPair(IntPtr HWhd, string Path);
        private record PathRecentUsed(string Path, DateTime RecentUsed);

        private static List<Folder> LoadFolderList()
        {
            var folderList = new List<Folder>();
            try
            {
                var folderListJson = Properties.Settings.Default.SavedFolderList;
                if (!string.IsNullOrEmpty(folderListJson))
                {
                    var tempList = JsonSerializer.Deserialize<List<PathRecentUsed>>(folderListJson);
                    if (tempList != null)
                    {
                        folderList.AddRange(tempList.Select(t => new Folder(t.Path, t.RecentUsed)));
                    }
                }
            }
            catch { }

            foreach (var folder in folderList)
            {
                Debug.WriteLine($"Loaded {folder.Path}, {folder.RecentUsed.ToString()}");
            }
            return folderList;
        }
         private static void SaveFolderList(IEnumerable<Folder> folders)
        {
            var saveFolderList = folders.Where(f => f.IsTouched).ToList();
            foreach (var folder in saveFolderList)
            {
                Debug.WriteLine($"Save {folder.Path}, {folder.RecentUsed.ToString()}");
            }
            var tempList = saveFolderList.Select(f => new PathRecentUsed(f.Path, f.RecentUsed)).ToList();
            var folderListJson = JsonSerializer.Serialize(tempList);
            Properties.Settings.Default.SavedFolderList = folderListJson;
            Properties.Settings.Default.Save();
        }

        private readonly ShellClass _shell = new ShellClass();
        private readonly int _maxFolderCount;
        private readonly int _maxMruFolderCount;
        private List<Folder> _folderList;
        

        public FolderList(int maxFolders, int maxMru)
        {
            _maxFolderCount = maxFolders;
            _maxMruFolderCount = maxMru;

            _folderList = LoadFolderList();
        }

        public void Save()
        {
            SaveFolderList(_folderList);
        }

        public IReadOnlyList<Folder> Update()
        {
            // 1. MRU対象外の項目を削除
            foreach (var folder in _folderList.AsEnumerable().Reverse().ToArray())
            {
                if (!folder.IsTouched)
                {
                    _folderList.Remove(folder);
                }
            }
            // 2. MRU対象数より後の項目を削除
            while (_folderList.Count > _maxMruFolderCount)
            {
                _folderList.RemoveAt(_folderList.Count - 1);
            }
            // 3. 新しいフォルダーをリストへ追加
            foreach (var wndPath in GetWindowFolderPairs())
            {
                if (!_folderList.Any(f => string.Equals(f.Path, wndPath.Path, StringComparison.OrdinalIgnoreCase)))
                {
                    _folderList.Add(new Folder(wndPath.Path));
                    if (_folderList.Count >= _maxFolderCount)
                    {
                        break;
                    }
                }
            }
            _folderList.Sort();
            return _folderList;
        }

        public IntPtr FindWindow(string path)
        {
            var wndFolder = GetWindowFolderPairs()
                .FirstOrDefault(wf => string.Compare(wf.Path, path, StringComparison.OrdinalIgnoreCase) == 0);
            if (wndFolder != default)
            {
                Debug.WriteLine($"FindWindow Path: {path}, WndFolder: {wndFolder.Path}");
            }
            return wndFolder?.HWhd ?? IntPtr.Zero;
        }

        private IEnumerable<WndPathPair> GetWindowFolderPairs()
        {
            var result = new List<WndPathPair>();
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
                    if (path.StartsWith("::{"))
                    {
                        continue;
                    }
                    Debug.WriteLine($"GetWindowFolderPairs {path}");
                    result.Add(new WndPathPair((IntPtr)win.HWND, path));
                }
                catch { }
            }
            return result;
        }

    }
}
