using System.IO;
using Converter.IU.ConvertedEntities;
using NetOffice.OfficeApi.Enums;
using NetOffice.PowerPointApi;
using NetOffice.OfficeApi;
using Shape = NetOffice.PowerPointApi.Shape;
using Converter.IU.ConvertedEntities.Presentation;
using Slide = NetOffice.PowerPointApi.Slide;

namespace Converter.IU.Converter
{
    public class PresentationConverter : Converter
    {
        private string slideText;

        public PresentationConverter(FileStream file) : base(file)
        {
        }

        public PresentationConverter(string filepath) : base(filepath)
        {
        }

        public override AbstractConvertedEntity Convert(string uuid)
        {
            Application pptApp = null;

            try
            {
                pptApp = new Application();
                Presentation pptPresentation;
                try
                {
                    pptPresentation = pptApp.Presentations.Open(Filepath + "::FAKE::FAKE", MsoTriState.msoTrue,
                        MsoTriState.msoFalse, MsoTriState.msoFalse);
                }
                catch
                {
                    pptPresentation = pptApp.Presentations.Open2007(Filepath + "::FAKE::FAKE", MsoTriState.msoTrue,
                        MsoTriState.msoFalse, MsoTriState.msoFalse, MsoTriState.msoTrue);
                }

                int slideWidth = (int)pptPresentation.PageSetup.SlideWidth;
                int slideHeight = (int)pptPresentation.PageSetup.SlideHeight;
                ConvertedPresentation convertedPresentation = new ConvertedPresentation(Filepath, uuid);

                var i = 0;

                while (Directory.Exists(Path.Combine(DocumentStorage.DocumentStorage.ExtractDirectory, uuid, i.ToString())))
                {
                    i++;
                }

                var SaveDirectory = Path.Combine(DocumentStorage.DocumentStorage.ExtractDirectory, uuid, i.ToString());

                Directory.CreateDirectory(SaveDirectory);

                foreach (Slide slide in pptPresentation.Slides)
                {
                    string slideIndex = slide.SlideIndex.ToString().PadLeft(2, '0');
                    slideText = "";
                    foreach (Shape shape in slide.Shapes)
                    {
                        GetChildShapes(shape);
                    }

                    string slideImagePath = Path.Combine(SaveDirectory, $"slide_{slideIndex}.jpg");

                    slide.Export(slideImagePath, "jpg", slideWidth, slideHeight);

                    convertedPresentation.AddChild(new ConvertedEntities.Presentation.Slide
                    {
                        SlideImagePath = slideImagePath,
                        SlideText = slideText
                    });
                }

                return convertedPresentation;
            }
            finally
            {
                if (pptApp != null)
                {
                    pptApp.Quit();
                    pptApp.Dispose();
                }
            }
        }

        public void GetChildShapes(Shape shape)
        {

            if (shape.HasSmartArt == MsoTriState.msoTrue)
            {
                var val1 = shape.SmartArt;

                foreach (SmartArtNode node in val1.AllNodes)
                {
                    slideText += node.TextFrame2.TextRange.Text + "<br>";
                }
            }
            else if (shape.HasTextFrame == MsoTriState.msoTrue && shape.TextFrame.HasText == MsoTriState.msoTrue)
            {

                slideText += shape.TextFrame.TextRange.Text;
                slideText += "<br>";
            }
            else if (shape.Type == MsoShapeType.msoGroup)
            {

                foreach (Shape child in shape.GroupItems)
                {

                    GetChildShapes(child);
                }
            }
        }
    }
}