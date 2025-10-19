using System;
using System.IO;
using System.Text;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Archive;
using SharpCompress.Archives;
using UtfUnknown;

namespace Converter.IU.Converter
{
    public class ArchiveDocumentConverter : Converter
    {
        public ArchiveDocumentConverter(FileStream file) : this(file.Name)
        {
        }

        public ArchiveDocumentConverter(string filepath) : base(filepath)
        {
        }

        public override AbstractConvertedEntity Convert(string uuid)
        {
            ConvertedArchive convertedArchive = new ConvertedArchive(Filepath, uuid);

            var opts = new SharpCompress.Readers.ReaderOptions();
            opts.ArchiveEncoding = new SharpCompress.Common.ArchiveEncoding();
            opts.ArchiveEncoding.CustomDecoder = (data, x, y) =>
            {
                if (data.Length > 0)
                {
                    DetectionResult result = CharsetDetector.DetectFromBytes(data);
                    DetectionDetail resultDetected = result.Detected;
                    Encoding encoding = resultDetected.Encoding;
                    return encoding.GetString(data);
                } else
                {
                    return null;
                }
            };

            var archive = ArchiveFactory.Open(Filepath, opts);
            archive.WriteToDirectory(FileDirectoryPath, new SharpCompress.Common.ExtractionOptions()
            {
                ExtractFullPath = true,
                Overwrite = true
            });
            


            foreach (var archiveEntry in archive.Entries)
            {
                try
                {
                    // archiveEntry.WriteToDirectory(FileDirectoryPath, new SharpCompress.Common.ExtractionOptions() { ExtractFullPath = true, Overwrite = true });
                    _logger.Info("getting converter for entry " + archiveEntry.Key + "; Combined path " + Path.Combine(FileDirectoryPath, archiveEntry.Key));
                    Converter converter = GetConverter(Path.Combine(FileDirectoryPath, archiveEntry.Key));
                    convertedArchive.AddChildren(converter.Convert(uuid));
                }
                catch (ArgumentException e)
                {
                    _logger.Info(e.Message);
                }
            }
            
            archive.Dispose();

            return convertedArchive;
        }
    }
}