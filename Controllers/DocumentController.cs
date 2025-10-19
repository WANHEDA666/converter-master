using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using Converter.IU.DocumentStorage;
using Converter.IU.DocumentStorage.Cloud;
using Converter.Workers;
using Hangfire;
using NLog;

namespace Converter.Controllers
{
    public class DocumentController : Controller
    {
        private readonly ILogger _logger = NLog.LogManager.GetCurrentClassLogger();
        
        protected override void OnException(ExceptionContext filterContext)
        {
            filterContext.ExceptionHandled = true;

            //Log the error!!
            _logger.Error(filterContext.Exception);

            //Redirect or return a view, but not both.
            filterContext.Result = RedirectToAction("Index");
        }
        
        // GET
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Load(string fileUuid, HttpPostedFileBase upload, CloudLoader loader)
        {
            _logger.Info("document load");
            string projectDirPath = AppDomain.CurrentDomain.BaseDirectory;
            string extractFolderPath = Path.Combine(projectDirPath, "extractDirectory");
            string fileUuidPath = Path.Combine(extractFolderPath, fileUuid);
            if (Directory.Exists(fileUuidPath))
            {
                (new DirectoryInfo(fileUuidPath)).Delete(true);
            }

            string filename = upload.FileName.Replace(' ', '_');
            Directory.CreateDirectory(fileUuidPath);
            string loadedFilePath = Path.Combine(fileUuidPath, filename);
            upload.SaveAs(loadedFilePath);
            loader.Upload($"{fileUuid}/{filename}", loadedFilePath);

            IU.Converter.Converter converter = IU.Converter.Converter.GetConverter(loadedFilePath);
            var result = converter.Convert("s");
            DocumentStorage.SaveInCloudConverted(result);
            Directory.Delete(Path.Combine(DocumentStorage.ExtractDirectory, fileUuid), true);

            return RedirectToAction("Index");
        }
    }
}