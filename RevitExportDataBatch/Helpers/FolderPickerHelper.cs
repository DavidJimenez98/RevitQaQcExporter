using System;
using Microsoft.Win32;

namespace RevitExportDataBatch.Helpers
{
    public static class FolderPickerHelper
    {
        public static string? SelectFolder(string description)
        {
            var dialog = new OpenFolderDialog
            {
                Title = description,
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                return dialog.FolderName;
            }

            return null;
        }
    }
}
