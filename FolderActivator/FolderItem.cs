using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Diagnostics;

namespace FolderActivator
{
    public record FolderItem : IComparable
    {
        public string Folder { get; init; }
        public IReadOnlyList<string> Segments { get; init; }

        public FolderItem(string folder)
        {
            this.Folder = folder;
            this.Segments = folder.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        public int CompareTo(object? other)
        {
            if (other == null || other is not FolderItem otherFolder)
            {
                return 1;
            }
            int Comp()
            {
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
            var r = Comp();
            Debug.WriteLine($"CompareTo {this.Folder}, {otherFolder.Folder} => {r}");
            return r;
        }
    }
}
