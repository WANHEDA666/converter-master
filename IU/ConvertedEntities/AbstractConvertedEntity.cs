using System.IO;

namespace Converter.IU.ConvertedEntities
{
    public abstract class AbstractConvertedEntity
    {
        public readonly string Filepath;
        public DocumentType Type;
        public string Filename;

        public string FileKey
        {
            get
            {
                return $"{Uuid}/{Filename}";
            }
        }

        public string Uuid { get; set; }


        public AbstractConvertedEntity(string filepath, string uuid)
        {
            Filepath = filepath;
            Uuid = uuid;
            Filename = Path.GetFileName(filepath);
        }
    }
}