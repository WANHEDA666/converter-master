using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Helpers;
using Converter.IU.ConvertedEntities;
using Converter.IU.DocumentStorage.Cloud;
using Converter.Utils;
using NLog;

namespace Converter.IU.DocumentStorage
{
    public static class DocumentStorage
    {
        private static readonly ILogger Logger = NLog.LogManager.GetCurrentClassLogger();
        
        public static readonly string ExtractDirectory =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "extractDirectory");
        public static void SaveInCloudConverted(AbstractConvertedEntity convertedEntity)
        {
            Logger.Info($"load in cloud {convertedEntity.Filename}");
            var loader = CloudLoader.GetLoader(convertedEntity);
            loader.Load();
        }

        public static void DownloadSourceDocument(string downloadPath, string savePath)
        {
            WebClient myWebClient = new WebClient();
            NameValueCollection config = ConfigurationManager.AppSettings;
            downloadPath = "https://" + config["AwsS3BucketName"] + "/" + downloadPath;
            Logger.Info($"load from {downloadPath}");

            myWebClient.DownloadFile(downloadPath, ExtractDirectory + "\\" + savePath);
        }

        public static void DeleteUuidFolder(string uuid)
        {
            string fileUuidPath = Path.Combine(ExtractDirectory, uuid);
            if (Directory.Exists(fileUuidPath))
            {
                new DirectoryInfo(fileUuidPath).Delete(true);
            }
        }

        public static void CreateUuidFolder(string uuid)
        {
            string fileUuidPath = Path.Combine(ExtractDirectory, uuid);
            Directory.CreateDirectory(fileUuidPath);
        }
    }
}