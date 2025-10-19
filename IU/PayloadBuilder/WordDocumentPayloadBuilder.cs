using System.Linq;
using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Word;
using Newtonsoft.Json.Linq;

namespace Converter.IU.PayloadBuilder
{
    public class WordDocumentPayloadBuilder : PayloadBuilder
    {
        public override JObject PayloadBuild(bool isChild = false)
        {
            var result = BuildBasePayload();
            result.Add(new JProperty("is-child", isChild));
            result.Add(new JProperty("html", ((ConvertedWord) ConvertedEntity).Html));
            result.Add(new JProperty("image-count", ((ConvertedWord) ConvertedEntity).Images.Count()));
            return result;
        }

        public WordDocumentPayloadBuilder(AbstractConvertedEntity convertedEntity) : base(convertedEntity)
        {
        }
    }
}