using Converter.IU.ConvertedEntities;
using Converter.IU.ConvertedEntities.Archive;
using Newtonsoft.Json.Linq;

namespace Converter.IU.PayloadBuilder
{
    public class ArchiveDocumentPayloadBuilder : PayloadBuilder
    {
        public override JObject PayloadBuild(bool isChild = false)
        {
            var result = BuildBasePayload();
            result.Add(new JProperty("is-child", isChild));
            JArray children = new JArray();
            foreach (var child in ((ConvertedArchive) ConvertedEntity).Children)
            {
                var childBuilder = PayloadBuilder.GetPayloadBuilder(child);
                children.Add(childBuilder.PayloadBuild(true));
            }

            result.Add(new JProperty("children", children));
            return result;
        }

        public ArchiveDocumentPayloadBuilder(AbstractConvertedEntity convertedEntity) : base(convertedEntity)
        {
        }
    }
}