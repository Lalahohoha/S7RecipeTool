using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Splat;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RecipeToolTest.Helper
{
    public class LogFileManager
    {
        //private readonly IStorageProvider _storageProvider;
        private IStorageFile? _logFile;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public async Task InitializeAsync(Window window)
        {
            var logsFolder = await window.StorageProvider.TryGetWellKnownFolderAsync(WellKnownFolder.Documents);
            if (logsFolder != null)
            {
                var logFolder = await logsFolder.CreateFolderAsync("logs");
                var fileName = $"app_{DateTime.Now:yyyyMMdd}.log";
                _logFile = await logFolder!.CreateFileAsync(fileName);
            }
        }

        public async Task WriteLogAsync(string message, LogLevel level = LogLevel.Info)
        {
            if (_logFile == null) return;
            await _lock.WaitAsync();
            try
            {
                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}][{level}]{message}{Environment.NewLine}";
                await using var stream = await _logFile.OpenWriteAsync();
                stream.Seek(0, SeekOrigin.End);
                await using var writer = new StreamWriter(stream);
                await writer.WriteAsync(logEntry);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<string> ReadLogsAsync()
        {
            if (_logFile == null) return string.Empty;
            await using var stream = await _logFile.OpenReadAsync();
            stream.Seek(0, SeekOrigin.End);
            var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
