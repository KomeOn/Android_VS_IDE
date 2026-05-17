using Android_VS_IDE.ViewModels;
using Microsoft.Maui.Controls;
using Android_VS_IDE.Services;
using System.Text.Json;
//using/ Android.App;

namespace Android_VS_IDE
{
    public partial class  MainPage: ContentPage
    {
        private readonly FileService _fileService = new();
        private EditorViewModel ViewModel => (EditorViewModel)BindingContext;
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new EditorViewModel();
            LoadEditor();
        }

        private async void LoadEditor()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("editor/index.html");
            using var reader = new StreamReader(stream);
            string html = await reader.ReadToEndAsync();

            EditorWebView.Source = new HtmlWebViewSource { Html = html };
        }

        private async Task SetEditorText()
        {
            string script = "setEditorContent('print(\"Hello from C#\")')";

            await EditorWebView.EvaluateJavaScriptAsync(script);
        }

        private async Task OpenPythonFile()
        {
            var fResult = await _fileService.OpenPythonFile();
            ViewModel.CurrentFilePath = fResult.FilePath ?? "";
            
            if (!fResult.Success)
            {
                if (fResult.ErrorMessage != "File Selection Cancelled")
                {
                    await DisplayAlertAsync(
                        "Error",
                        fResult.ErrorMessage ?? "Unknow error",
                        "Ok");
                }

                return;
            }

            string content = fResult.Content ?? "";

            string base64 =
    Convert.ToBase64String(
        System.Text.Encoding.UTF8
        .GetBytes(content));

            string script =
                $"setEditorContent('{base64}')";

            string result =
    await EditorWebView
        .EvaluateJavaScriptAsync(
           script);
        }

        private async Task SavePythonFile()
        {
            if (string.IsNullOrWhiteSpace(ViewModel.CurrentFilePath))
            {
                await DisplayAlertAsync(
                    "No file",
                    "Please open a Python file first.",
                     "Ok"
                    );
                return;
            }

            string? base64Content = await EditorWebView.EvaluateJavaScriptAsync("getEditorContent()");

            if (string.IsNullOrWhiteSpace(base64Content))
            {
                await DisplayAlertAsync(
                    "Save Failed",
                    "Editor content is empty.",
                    "Ok"
                    );

                return;
            }

            string cleanedBase64 =
                base64Content
                    .Replace("\"", "")
                    .Replace("\\", "")
                    .Trim();

            await DisplayAlertAsync(
                "Base64 Result",
                base64Content ?? "null",
                "OK");

            string decodedContent =
                System.Text.Encoding.UTF8
                    .GetString(
                        Convert.FromBase64String(
                            cleanedBase64));

            await DisplayAlertAsync(
                "Raw JS Result",
                decodedContent ?? "null",
                "OK");
  
            await File.WriteAllTextAsync(
                ViewModel.CurrentFilePath,
                decodedContent);

            await DisplayAlertAsync(
                "File Saved",
                "The file has been saved successfully.",
                "Ok");
        }

        private async void OnOpenClicked(
            object? sender,
            EventArgs e)
        {
            await OpenPythonFile();
        }

            private async void OnSaveClicked(
        object sender,
        EventArgs e)
            {
                await SavePythonFile();
            }
    }
}