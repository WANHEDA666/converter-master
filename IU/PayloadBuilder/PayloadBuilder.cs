using System;
using System.IO;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Archive;
using Converter.IU.ConvertedEntities.Presentation;
using Converter.IU.ConvertedEntities.Word;
using Converter.IU.Converter;
using Converter.Utils;
using Newtonsoft.Json.Linq;

namespace Converter.IU.PayloadBuilder
{
    public abstract class PayloadBuilder
    {
        protected readonly AbstractConvertedEntity ConvertedEntity;

        protected PayloadBuilder(AbstractConvertedEntity convertedEntity)
        {
            ConvertedEntity = convertedEntity;
        }

        public abstract JObject PayloadBuild(bool isChild = false);

        protected JObject BuildBasePayload()
        {
            
            JObject result = new JObject
            {
                new JProperty("success", true),
                new JProperty("document-type", (int) ConvertedEntity.Type),
                new JProperty("uuid", ConvertedEntity.Uuid),
                new JProperty("file-name", Path.GetFileName(ConvertedEntity.Filepath)),
                new JProperty("file-extension", Path.GetExtension(ConvertedEntity.Filepath)),
                new JProperty("file-size",
                    new FileInfo(ConvertedEntity.Filepath ?? throw new InvalidOperationException()).Length),
                new JProperty("file-key", ConvertedEntity.FileKey),
                new JProperty("checksum", Helper.CreateCheckSum(ConvertedEntity.Filepath)),
            };
            return result;
        }

        public static PayloadBuilder GetPayloadBuilder(AbstractConvertedEntity convertedEntity)
        {
            Type convertedEntityType = convertedEntity.GetType();
            if (convertedEntityType == typeof(ConvertedWord))
            {
                return new WordDocumentPayloadBuilder(convertedEntity);
            }

            if (convertedEntityType == typeof(ConvertedPresentation))
            {
                return new PresentationPayloadBuilder(convertedEntity);
            }

            if (convertedEntityType == typeof(ConvertedArchive))
            {
                return new ArchiveDocumentPayloadBuilder(convertedEntity);
            }

            throw new ArgumentException("Unknown file extension");
        }
    }
}