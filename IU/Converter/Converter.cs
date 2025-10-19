using System;
using System.IO;
using System.Linq;
using System.Threading;
using Converter.IU.ConvertedEntities;
using Converter.Utils;
using NLog;


namespace Converter.IU.Converter
{
    public abstract class Converter
    {
        public string Filepath { get; }
        protected string FileDirectoryPath { get; }
        protected string FileNameWithoutExtension { get; }
        protected string FileExtension { get; }
        
        protected readonly ILogger _logger = NLog.LogManager.GetCurrentClassLogger();
        protected static readonly TimeSpan DefaultStaTimeout = TimeSpan.FromMinutes(1);

        protected Converter(FileStream file) : this(file.Name)
        {
        }

        protected Converter(string filepath)
        {
            Filepath = filepath;
            FileDirectoryPath = Path.GetDirectoryName(filepath);
            FileNameWithoutExtension = Path.GetFileNameWithoutExtension(filepath);
            FileExtension = Path.GetExtension(filepath);
        }

        public abstract AbstractConvertedEntity Convert(string uuid);

        public static Converter GetConverter(string filePath)
        {
            string fileExtension = Path.GetExtension(filePath).Trim('.');

            if (DocumentsExtensions.PresentationExtensions.Contains(fileExtension))
            {
                return new PresentationConverter(filePath);
            }

            if (DocumentsExtensions.WordDocumentExtensions.Contains(fileExtension))
            {
                return new WordDocumentConverter(filePath);
            }

            if (DocumentsExtensions.ArchiveDocumentExtensions.Contains(fileExtension))
            {
                return new ArchiveDocumentConverter(filePath);
            }

            throw new ArgumentException($"Unknown file extension - {fileExtension}");
        }

        public static Converter GetConverter(FileStream file)
        {
            string filePath = file.Name;
            return GetConverter(filePath);
        }
        
        private static T RunOnSta<T>(Func<T> func, TimeSpan? timeout = null)
        {
            T result = default(T);
            Exception error = null;
            var done = new ManualResetEventSlim(false);

            var t = new Thread(() =>
            {
                try { result = func(); }
                catch (Exception ex) { error = ex; }
                finally { done.Set(); }
            });

            t.IsBackground = true;
            t.SetApartmentState(ApartmentState.STA);
            t.Start();

            var to = timeout ?? DefaultStaTimeout;
            if (!done.Wait(to))
                throw new TimeoutException($"STA task exceeded {to}.");

            if (error != null) throw error;
            return result;
        }

        protected static void RunOnSta(Action action, TimeSpan? timeout = null) =>
            RunOnSta(() => { action(); return true; }, timeout);
    }
}