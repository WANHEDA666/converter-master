using System;
using System.IO;
using Converter.IU.DocumentStorage;
using Converter.IU.PayloadBuilder;
using Converter.Utils;
using Newtonsoft.Json.Linq;
using NLog;

namespace Converter.Workers
{
    public class BackgroundDocumentProcessing
    {
        private readonly ILogger _logger = LogManager.GetCurrentClassLogger();

        public void Process(string processingFilePath, string uuid)
        {
            JObject payload = null;
            _logger.Info("BackgroundDocumentProcessing start with file {0}", processingFilePath);
            try
            {
                IU.Converter.Converter converter = IU.Converter.Converter.GetConverter(processingFilePath);
                var result = converter.Convert(uuid);
                DocumentStorage.SaveInCloudConverted(result);
                PayloadBuilder payloadBuilder = PayloadBuilder.GetPayloadBuilder(result);
                payload = payloadBuilder.PayloadBuild();
                Directory.Delete(Path.Combine(DocumentStorage.ExtractDirectory, uuid), true);
            }
            catch (Exception e)
            {
                payload = new JObject
                {
                    new JProperty("success", false),
                    new JProperty("uuid", uuid)
                };
                _logger.Error(e.ToString());
            }
            finally
            {
                var publisher = new Publisher();
                try {
                    publisher.Publish(payload);
                }
                finally
                {
                    publisher.Dispose();
                }
            }

            _logger.Info("BackgroundDocumentProcessing end with file {0}", processingFilePath);
        }
    }
}