using System;
using System.Collections.Generic;
using System.Text;

namespace Android_VS_IDE.Services
{
    public class FileService
    {
        public class FileOpenResult
        {
            public bool Success { get; set; }

            public string? ErrorMessage { get; set; }

            public string? Content { get; set; }

            public string? FileName { get; set; }

            public string? FilePath { get; set; }
        }
        public async Task<FileOpenResult> OpenPythonFile()
        {
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Select a python file",
                });

            if (result == null)
            {
                return new FileOpenResult
                {
                    Success = false,
                    ErrorMessage = "File selection cancelled."
                };
            }

            if (string.IsNullOrWhiteSpace(result.FileName) || !result.FileName.EndsWith(".py",StringComparison.OrdinalIgnoreCase))
            {
                return new FileOpenResult
                {
                    Success = false,
                    ErrorMessage =
                        "Please select a Python (.py) file."
                };
            }

            using var stream = await result.OpenReadAsync();

            using var reader = new StreamReader(stream);

            string content = await reader.ReadToEndAsync();
            return new FileOpenResult
            {
                Success = true,
                Content = content,
                FileName = result.FileName,
                FilePath = result.FullPath
            };
        }
    }
}
