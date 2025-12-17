using Microsoft.Win32;
using System.Collections.Generic;
using System.Linq;

namespace ADBConnect.Helpers
{
    public static class DialogHelper
    {
        public static string? OpenFileDialog(string title = "בחר קובץ", string filter = "All Files (*.*)|*.*")
        {
            var dialog = new OpenFileDialog
            {
                Title = title,
                Filter = filter,
                CheckFileExists = true,
                CheckPathExists = true
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public static List<string> OpenMultipleFilesDialog(string title = "בחר קבצים", string filter = "APK Files (*.apk)|*.apk")
        {
            var dialog = new OpenFileDialog
            {
                Title = title,
                Filter = filter,
                CheckFileExists = true,
                CheckPathExists = true,
                Multiselect = true
            };

            return dialog.ShowDialog() == true ? dialog.FileNames.ToList() : new List<string>();
        }

        public static string? SaveFileDialog(string title = "שמור קובץ", string filter = "All Files (*.*)|*.*", string defaultFileName = "")
        {
            var dialog = new SaveFileDialog
            {
                Title = title,
                Filter = filter,
                FileName = defaultFileName,
                CheckPathExists = true
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }
    }
}

