using System.Collections.Generic;
using System.IO;
using Ganss.XSS;

namespace Converter.IU.ConvertedEntities.Word
{
    public class ConvertedWord : AbstractConvertedEntity
    {
        public readonly IEnumerable<string> Images = new List<string>();
        public string Html;

        public ConvertedWord(string filepath, string sourceFilePath, string uuid) : base(sourceFilePath, uuid)
        {
            var sanitizer = new HtmlSanitizer();
            sanitizer.AllowedAttributes.Add("class");
            var html = File.ReadAllText(filepath);
            Html = sanitizer.Sanitize(html);
            Type = DocumentType.Word;
        }

        public void AddImagesArray(string[] images)
        {
            ((List<string>) Images).AddRange(images);
        }
    }
}