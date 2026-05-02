using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace FolderActivator
{
    public record FolderActivationItem
    {
        public Keys Key { get; init; }
        public string Folder { get; init; }

        public FolderActivationItem()
        {
            this.Key = Keys.None;
            this.Folder = string.Empty;
        }

        public FolderActivationItem(Keys key, string folder)
        {
            this.Key = key;
            this.Folder = folder;
        }
    }
}
