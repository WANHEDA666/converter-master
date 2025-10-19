using System.IO;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Presentation;
using Newtonsoft.Json.Linq;

namespace Converter.IU.PayloadBuilder
{
    public class PresentationPayloadBuilder : PayloadBuilder
    {
        public override JObject PayloadBuild(bool isChild = false)
        {
            var result = BuildBasePayload();
            result.Add(new JProperty("is-child", isChild));
            JArray slides = new JArray();
            foreach (var slide in ((ConvertedPresentation) ConvertedEntity).Slides)
            {
                string folderName = Path.GetFileName(Path.GetDirectoryName(slide.SlideImagePath));

                var jSlide = new JObject
                {
                    new JProperty("description", slide.SlideText),
                    new JProperty("slide-url", folderName + "/" + Path.GetFileName(slide.SlideImagePath))
                };

                slides.Add(jSlide);
            }


            result.Add(new JProperty("slides", slides));
            return result;
        }

        public PresentationPayloadBuilder(AbstractConvertedEntity convertedEntity) : base(convertedEntity)
        {
        }
    }
}