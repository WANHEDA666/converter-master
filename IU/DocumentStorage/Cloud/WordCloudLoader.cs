using System;
using System.IO;
using Amazon.S3;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Word;

namespace Converter.IU.DocumentStorage.Cloud
{
    public class WordCloudLoader : CloudLoader
    {
        public WordCloudLoader(AbstractConvertedEntity convertedEntity) : base(convertedEntity)
        {
        }

        public override void Load(bool loadfile = false)
        {
            if (loadfile)
            {
                Upload(ConvertedEntity.FileKey, ConvertedEntity.Filepath);
            }

            foreach (string image in ((ConvertedWord) ConvertedEntity).Images)
            {
                string imageName = Path.GetFileName(image);
                // as we have smth like uuid/1/file.files/..*
                string folderName = Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(image)));
                string key = $"{ConvertedEntity.Uuid}/{folderName}/{imageName}";
                Upload(key, image);
            }
        }
    }
}