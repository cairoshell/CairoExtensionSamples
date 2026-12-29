using CairoDesktop.Application.Interfaces;
using CairoDesktop.Application.Structs;
using CairoDesktop.Infrastructure.ObjectModel;
using ManagedShell.ShellFolders;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace CopyPath
{
    public class CopyPathCommand : ICairoCommand
    {
        public ICairoCommandInfo Info { get; } = new CopyPathCommandInfo();

        public bool Execute(params (string name, object value)[] parameters)
        {
            // Cairo provides the path of the item that was right-clicked
            string path = parameters.FirstOrDefault(p => p.name == "Path").value as string;

            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            Clipboard.SetDataObject(path, true);
            return true;
        }
    }

    /// <summary>
    /// Implementing ICairoShellItemCommandInfo adds the command to the menu for files and folders
    /// </summary>
    public class CopyPathCommandInfo : ICairoShellItemCommandInfo
    {
        public string Identifier => "CairoExtensionSamples.CopyPath";

        public string Description => "Copies the path of the specified file or folder to the clipboard.";

        public string Label => "Copy path";

        public bool IsAvailable => true;

        public IReadOnlyCollection<CairoCommandParameter> Parameters { get; } = new[]
        {
            new CairoCommandParameter
            {
                Name = "Path",
                Description = "Path to copy",
                IsRequired = true
            }
        };

        public string LabelForShellItem(ShellItem item) => Label;

        // Items such as This PC aren't part of the file system, so they have no path to copy
        public bool IsAvailableForShellItem(ShellItem item) => item.IsFileSystem;
    }
}
