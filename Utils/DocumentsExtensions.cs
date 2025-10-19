namespace Converter.Utils
{
    public struct DocumentsExtensions
    {
        public static readonly string[] PresentationMimes = {
            "application/vnd.oasis.opendocument.presentation", //odp
            "application/vnd.ms-powerpoint", // ppt, pps, pot
            "application/vnd.openxmlformats-officedocument.presentationml.presentation", // pptx
            "application/vnd.openxmlformats-officedocument.presentationml.slideshow", // ppsx
            "application/vnd.ms-powerpoint.presentation.macroEnabled.12", // pptm
        };

        public static readonly string[] PresentationExtensions = {
            "odp",
            "ppt",
            "pps",
            "pot",
            "pptx",
            "ppsx",
            "pptm"
        };

        public static readonly string[] WordDocumentMimes = {
            "application/vnd.oasis.opendocument.text", // odt
            "application/msword", //doc
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document", //docx
            "text/plain", // txt
            "application/pdf" // pdf
        };

        public static readonly string[] WordDocumentExtensions = {
            "odt",
            "doc",
            "docx",
            "txt",
            "pdf"
        };

        public static readonly string[] ArchiveDocumentExtensions = {
            "rar", "zip"
        };
    }
}