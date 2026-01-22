using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ParallelHasher.Models;
using ParallelHasher.Services;
using MessageBox = System.Windows.MessageBox;

namespace ParallelHasher;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly HashingService hashingService = new();
    private CancellationTokenSource? cts;

    public MainWindow()
    {
        InitializeComponent();
        CancelButton.IsEnabled = false;
    }

    private async void StartButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            StartButton.IsEnabled = false;
            CancelButton.IsEnabled = true;

            cts = new CancellationTokenSource();

            var folderPath = FolderPathTextBox.Text?.Trim() ?? "";
            var recursive = RecursiveCheckBox.IsChecked == true;

            int maxDop = ParseMaxDop(MaxDopTextBox.Text);

            var files = hashingService.GetFiles(folderPath, recursive);
            if (files.Count == 0)
            {
                MessageBox.Show("No files found.");
                return;
            }

            var progress = new Progress<ProgressInfo>(info =>
                {
                    ProgressBar.Maximum = info.Total;
                    ProgressBar.Minimum = info.Processed;
                    ProgressLabel.Text = $"{info.Processed}/{info.Total}    ({info.PercentComplete:0.0}%)";
                }
            );

            //Sequential Run
            ProgressLabel.Text = "Sequential run...";
            ProgressBar.Value = 0;

            var sequential = await hashingService.RunSequentialAsync(files, progress, cts.Token);
            SeqTimeLabel.Text = $"{sequential.Elapsed.TotalMilliseconds:0} ms";

            //Parallel Run
            ProgressLabel.Text = "Parallel run...";
            ProgressBar.Value = 0;

            var parallel = await hashingService.RunParallelAsync(files, maxDop, progress, cts.Token);
            ParTimeLabel.Text = $"{parallel.Elapsed.TotalMilliseconds:0} ms";


            var speedup = sequential.Elapsed.TotalMilliseconds / Math.Max(1, parallel.Elapsed.TotalMilliseconds);
            SpeedupLabel.Text = $"{speedup:0.00}x";

            ResultsGrid.ItemsSource = parallel.Results;
            ProgressLabel.Text = $"Done, Errors: {parallel.ErrorCount}";
            
            FilesCountLabel.Text = $"Files: {files.Count}";
            ErrorsCountLabel.Text = $"Errors: {parallel.ErrorCount}";

        }
        catch (OperationCanceledException)
        {
            ProgressLabel.Text = "Cancelled";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error");
        }
        finally
        {
            CancelButton.IsEnabled = false;
            StartButton.IsEnabled = true;
        }
    }
    
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        cts?.Cancel();
    }
    
    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new FolderBrowserDialog();
        dialog.Description = "Select a folder to hash";
        dialog.ShowNewFolderButton = false;

        var result = dialog.ShowDialog();
        if (result == System.Windows.Forms.DialogResult.OK)
            FolderPathTextBox.Text = dialog.SelectedPath;
    }

    private static int ParseMaxDop(string? text)
    {
        if (int.TryParse(text, out var v) && v > 0) return v;
        return Environment.ProcessorCount;
    }

    private void ExportCsvButton_Click(object sender, RoutedEventArgs e)
    {
        if (ResultsGrid.ItemsSource is not IEnumerable<HashResult> results || !results.Any())
        {
            MessageBox.Show("No results to export.", "Export CSV");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            DefaultExt = "csv",
            FileName = $"hash_results_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };

        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
            return;

        try
        {
            var csv = new StringBuilder();
            csv.AppendLine("FilePath,FileSize,Status,Hash,ErrorMessage");

            foreach (var result in results)
            {
                csv.AppendLine($"\"{EscapeCsv(result.FilePath)}\",{result.FileSize},{result.Status},\"{EscapeCsv(result.Hash)}\",\"{EscapeCsv(result.ErrorMessage)}\"");
            }

            File.WriteAllText(dialog.FileName, csv.ToString());
            MessageBox.Show($"Exported {results.Count()} results to:\n{dialog.FileName}", "Export CSV");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to export CSV:\n{ex.Message}", "Error");
        }
    }

    private void ExportJsonButton_Click(object sender, RoutedEventArgs e)
    {
        if (ResultsGrid.ItemsSource is not IEnumerable<HashResult> results || !results.Any())
        {
            MessageBox.Show("No results to export.", "Export JSON");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "JSON files (*.json)|*.json",
            DefaultExt = "json",
            FileName = $"hash_results_{DateTime.Now:yyyyMMdd_HHmmss}.json"
        };

        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
            return;

        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(results, options);

            File.WriteAllText(dialog.FileName, json);
            MessageBox.Show($"Exported {results.Count()} results to:\n{dialog.FileName}", "Export JSON");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to export JSON:\n{ex.Message}", "Error");
        }
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value.Replace("\"", "\"\"");
    }
}