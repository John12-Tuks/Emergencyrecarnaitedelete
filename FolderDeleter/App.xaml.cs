using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Configuration;
using System.Data;

namespace FolderDeleter
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var folderPath = PathBox.Text?.Trim();

            StatusText.Text = "";
            DeleteBtn.IsEnabled = false;

            try
            {
                if (string.IsNullOrWhiteSpace(folderPath))
                    throw new ArgumentException("Please enter a folder path.");

                // Run the delete off the UI thread
                await Task.Run(() => DeleteFolderSafely(folderPath));

                StatusText.Text = $"✅ Deleted successfully:\n{folderPath}";
            }
            catch (DirectoryNotFoundException)
            {
                StatusText.Text = "⚠️ That folder does not exist.";
            }
            catch (UnauthorizedAccessException)
            {
                StatusText.Text = "⛔ Access denied. Try running as admin or choose another folder.";
            }
            catch (IOException ex)
            {
                StatusText.Text = $"⚠️ Folder is in use / locked:\n{ex.Message}";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"❌ Failed:\n{ex.Message}";
            }
            finally
            {
                DeleteBtn.IsEnabled = true;
            }
        }

        private static void DeleteFolderSafely(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException();

            // Optional safety: prevent deleting drive roots like C:\ 
            var full = Path.GetFullPath(folderPath).TrimEnd(Path.DirectorySeparatorChar);
            var root = Path.GetPathRoot(full)?.TrimEnd(Path.DirectorySeparatorChar);

            if (!string.IsNullOrEmpty(root) && string.Equals(full, root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Refusing to delete a drive root.");

            // Sometimes files are read-only; clear attributes first
            foreach (var file in Directory.EnumerateFiles(full, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(full, recursive: true);
        }
    }
}

}

