using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Archive;

namespace Converter.IU.DocumentStorage.Cloud
{
    public class ArchiveCloudLoader : CloudLoader
    {
        public ArchiveCloudLoader(AbstractConvertedEntity convertedEntity) : base(convertedEntity)
        {
        }

        public override void Load(bool loadfile = false)
        {
            if (loadfile)
            {
                Upload(ConvertedEntity.FileKey, ConvertedEntity.Filepath);
            }

            foreach (AbstractConvertedEntity convertedEntity in ((ConvertedArchive) ConvertedEntity).Children)
            {
                var loader = CloudLoader.GetLoader(convertedEntity);
                loader.Load(StoreArchiveInternals);
            }
        }
    }
}