using System.Collections.Generic;
using System.Linq;

namespace Converter.IU.ConvertedEntities.Presentation
{
    public class ConvertedPresentation : AbstractConvertedEntity
    {
        public readonly IEnumerable<Slide> Slides = new List<Slide>();

        public ConvertedPresentation(string filepath, string uuid) : base(filepath, uuid)
        {
            Type = DocumentType.Presentation;
        }

        public void AddChild(Slide slide)
        {
            ((List<Slide>) Slides).Add(slide);
        }
    }
}