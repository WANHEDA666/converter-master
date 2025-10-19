using Converter.Workers;

namespace Documents
{
    public class ApplicationPreload : System.Web.Hosting.IProcessHostPreloadClient
    {
        public void Preload(string[] parameters)
        {
            HangfireBootstrapper.Instance.Start();
            var testConsumer = new RabbitListener();
            testConsumer.Register();
        }
    }
}