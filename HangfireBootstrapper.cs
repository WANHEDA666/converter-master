using System;
using System.Web.Hosting;
using Hangfire;
using Hangfire.SqlServer;
using NLog;

namespace Documents
{
    public class HangfireBootstrapper : IRegisteredObject
    {
        public static readonly HangfireBootstrapper Instance = new HangfireBootstrapper();
        
        private readonly ILogger _logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly object _lockObject = new object();
        private bool _started;

        private BackgroundJobServer _backgroundJobServer;
        
        public void Start()
        {
            lock (_lockObject)
            {
                if (_started) return;
                _started = true;

                HostingEnvironment.RegisterObject(this);

                GlobalConfiguration.Configuration
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseNLogLogProvider()
                    .UseSqlServerStorage("HangfireConnection", new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                        QueuePollInterval = TimeSpan.Zero,
                        UseRecommendedIsolationLevel = true,
                        UsePageLocksOnDequeue = true,
                        DisableGlobalLocks = true,
                        PrepareSchemaIfNecessary = true
                    });

                var backgroundJobServerOptions = new BackgroundJobServerOptions {ServerName = "converter", WorkerCount = 2};
                _logger.Info(backgroundJobServerOptions.ServerName);
                
                _backgroundJobServer = new BackgroundJobServer(backgroundJobServerOptions);
            }
        }
        
        public void Stop()
        {
            lock (_lockObject)
            {
                var shutdownReason = HostingEnvironment.ShutdownReason.ToString();
                _logger.Info($"Reason {shutdownReason}");
                _backgroundJobServer?.Dispose();
                HostingEnvironment.UnregisterObject(this);
            }
        }
        
        void IRegisteredObject.Stop(bool immediate)
        {
            Stop();
        }
    }
}