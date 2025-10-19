using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Web;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Archive;
using Converter.IU.ConvertedEntities.Presentation;
using Converter.IU.ConvertedEntities.Word;
using Converter.IU.Converter;
using Converter.Utils;

namespace Converter.IU.DocumentStorage.Cloud
{
    public class CloudLoader
    {
        protected readonly AbstractConvertedEntity ConvertedEntity;
        protected readonly AmazonS3Client S3Client = S3ClientFactory.Create();
        protected readonly string BucketName;
        protected readonly bool StoreArchiveInternals;

        public CloudLoader()
        {
            NameValueCollection config = ConfigurationManager.AppSettings;
            BucketName = config["AwsS3BucketName"];
            StoreArchiveInternals = bool.Parse(config["storeArchiveInternals"]);
        }

        protected CloudLoader(AbstractConvertedEntity convertedEntity) : this()
        {
            ConvertedEntity = convertedEntity;
        }

        protected CloudLoader(AbstractConvertedEntity convertedEntity, string bucketName)
        {
            ConvertedEntity = convertedEntity;
            BucketName = bucketName;
        }

        public virtual void Load(bool loadfile = false)
        {
            throw new NotImplementedException();
        }

        public static CloudLoader GetLoader(AbstractConvertedEntity convertedEntity)
        {
            Type convertedEntityType = convertedEntity.GetType();
            if (convertedEntityType == typeof(ConvertedWord))
            {
                return new WordCloudLoader(convertedEntity);
            }

            if (convertedEntityType == typeof(ConvertedPresentation))
            {
                return new PresentationCloudLoader(convertedEntity);
            }

            if (convertedEntityType == typeof(ConvertedArchive))
            {
                return new ArchiveCloudLoader(convertedEntity);
            }

            throw new ArgumentException("Unknown document entity");
        }

        public void TransferObject(string filePath,string key)
        {
            TransferUtility fileTransferUtility = new TransferUtility(S3Client);
            fileTransferUtility.Download(Path.Combine(filePath,key), BucketName, key);
        }

        public void Upload(string key, string filePath, S3CannedACL access = null)
        {
            var contentType = MimeMapping.GetMimeMapping(Path.GetFileName(filePath));
            S3Client.PutObject(new PutObjectRequest
            {
                BucketName = BucketName,
                Key = key,
                FilePath = filePath,
                CannedACL = access ?? S3CannedACL.PublicRead,
                //MD5Digest = Helper.CreateCheckSum(filePath),
                ContentType = MimeMapping.GetMimeMapping(Path.GetFileName(filePath)),
                Headers = { CacheControl = $"max-age={365*24*60*60}"}
            });
        }
    }
}
