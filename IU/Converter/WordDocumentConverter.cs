using System;
using System.IO;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Word;
using NetOffice.WordApi;
using NLog;
using NetOffice.OfficeApi.Enums;
using NetOffice.WordApi.Enums;
using Task = System.Threading.Tasks.Task;

namespace Converter.IU.Converter
{
    public class WordDocumentConverter : Converter
    {
        private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

        public WordDocumentConverter(FileStream file) : base(file)
        {
        }

        public WordDocumentConverter(string filepath) : base(filepath)
        {
        }

        public override AbstractConvertedEntity Convert(string uuid)
        {
            Application application = new Application();
            Document doc = null;
            ConvertedWord convertedWord = null;
            var func = new Func<AbstractConvertedEntity>(() =>
            {
                try
                {
                    doc = application.Documents.OpenNoRepairDialog(
                        fileName: Filepath,
                        confirmConversions: MsoTriState.msoFalse,
                        readOnly: MsoTriState.msoFalse,
                        addToRecentFiles: MsoTriState.msoFalse,
                        passwordDocument: "FAKE",
                        passwordTemplate: "FAKE",
                        revert: MsoTriState.msoCTrue,
                        writePasswordDocument: "FAKE",
                        writePasswordTemplate: "FAKE",
                        format: WdOpenFormat.wdOpenFormatAuto,
                        encoding: MsoEncoding.msoEncodingAutoDetect,
                        visible: MsoTriState.msoFalse,
                        openAndRepair: MsoTriState.msoTrue,
                        documentDirection: WdDocumentDirection.wdLeftToRight,
                        noEncodingDialog: MsoTriState.msoTrue
                    );

                    var i = 0;

                    while (Directory.Exists(Path.Combine(DocumentStorage.DocumentStorage.ExtractDirectory, uuid,
                        i.ToString())))
                    {
                        i++;
                    }

                    var SaveDirectory = Path.Combine(DocumentStorage.DocumentStorage.ExtractDirectory, uuid,
                        i.ToString());

                    Directory.CreateDirectory(SaveDirectory);

                    string filePathWithoutExtension = Path.Combine(SaveDirectory, "file");

                    string resultFilePath = $"{filePathWithoutExtension}.htm";
                    string resultFileImagesPath = $"{filePathWithoutExtension}.files";

                    doc.WebOptions.Encoding = MsoEncoding.msoEncodingUTF8;
                    doc.SaveAs2(
                        fileName: resultFilePath,
                        fileFormat: WdSaveFormat.wdFormatFilteredHTML,
                        lockComments: MsoTriState.msoFalse
                    );

                    doc.Close();
                    doc.Dispose();
                    doc = null;

                    convertedWord = new ConvertedWord(resultFilePath, Filepath, uuid);
                    if (Directory.Exists(resultFileImagesPath))
                    {
                        string[] images = Directory.GetFiles(resultFileImagesPath);
                        if (images.Length > 0)
                        {
                            convertedWord.AddImagesArray(images);
                        }
                    }

                    convertedWord.Html = convertedWord.Html.Replace("file.files", $"#CloudHost#/{i}");

                    return convertedWord;
                }
                catch (Exception e)
                {
                    Logger.Error(e);
                    return null;
                }
                finally
                {
                    doc?.Close();
                    doc?.Dispose();
                    doc = null;
                    application?.Quit();
                    application?.Dispose();
                    application = null;
                }
            });

            var task = Task.Run(func);
            var timeWait = TimeSpan.FromMinutes(1);

            if (task.Wait(timeWait))
            {
                return task.Result;
            };

            doc?.Close();
            doc?.Dispose();
            application?.Quit();
            application?.Dispose();

            task.Dispose();
            return null;
        }
    }
}
