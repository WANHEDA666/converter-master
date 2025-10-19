using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Converter.IU.ConvertedEntities.Archive
{
    public class ConvertedArchive : AbstractConvertedEntity
    {
        public readonly IEnumerable<AbstractConvertedEntity> Children = new List<AbstractConvertedEntity>();

        public ConvertedArchive(string filepath, string uuid) : base(filepath, uuid)
        {
            Type = DocumentType.Archive;
        }

        public void AddChildren(AbstractConvertedEntity child)
        {
            ((List<AbstractConvertedEntity>) Children).Add(child);
        }
    }
}