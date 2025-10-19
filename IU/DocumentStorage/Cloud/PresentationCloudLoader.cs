using System.IO;
using System.Web;
using Amazon.S3;
using Amazon.S3.Model;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Presentation;
using Converter.Utils;
using NLog;

namespace Converter.IU.DocumentStorage.Cloud
{
    public class PresentationCloudLoader : CloudLoader
    {
        private readonly ILogger _logger = NLog.LogManager.GetCurrentClassLogger();

        public PresentationCloudLoader(AbstractConvertedEntity convertedEntity) : base(convertedEntity)
        {
        }

        public override void Load(bool loadfile = false)
        {
            // unused
            if (loadfile)
            {
                Upload(ConvertedEntity.FileKey, ConvertedEntity.Filepath);
            }

            foreach (Slide slide in ((ConvertedPresentation) ConvertedEntity).Slides)
            {
                string slideName = Path.GetFileName(slide.SlideImagePath);
                // something like 0021-123/1/slide_01.jpg
                // solution with 1 for archives
                string folderName = Path.GetFileName(Path.GetDirectoryName(slide.SlideImagePath));

                string key = $"{ConvertedEntity.Uuid}/{folderName}/{slideName}";

                _logger.Info("Trying to upload new " + key);
                
                Upload(key, slide.SlideImagePath);
            }
        }
    }
}