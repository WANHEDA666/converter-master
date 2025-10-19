using System;
using System.Configuration;
using System.IO;
using Converter.IU.DocumentStorage;
using Converter.Utils;
using Hangfire;
using Newtonsoft.Json.Linq;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Converter.Workers
{
    public class RabbitListener
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly string _queue;

        public RabbitListener()
        {
            var config = ConfigurationManager.AppSettings;
            ConnectionFactory factory = new ConnectionFactory
            {
                UserName = config[$"rabbitMQUser"],
                Password = config[$"rabbitMQPassword"],
                VirtualHost = config[$"rabbitMQVHost"],
                HostName = config[$"rabbitMQHostName"],
                Port = Convert.ToInt32(config[$"rabbitMQPort"])
            };
            _queue = config["rabbitMQQueue"];

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.BasicQos(0, 1, false);

            _connection.ConnectionShutdown += RabbitMQ_ConnectionShutdown;
        }

        private void OnConsumerConsumerCancelled(object sender, ConsumerEventArgs e)
        {
        }

        private void OnConsumerUnregistered(object sender, ConsumerEventArgs e)
        {
        }

        private void OnConsumerRegistered(object sender, ConsumerEventArgs e)
        {
        }

        private void OnConsumerShutdown(object sender, ShutdownEventArgs e)
        {
        }

        private void RabbitMQ_ConnectionShutdown(object sender, ShutdownEventArgs e)
        {
        }

        public void Register()
        {
            Logger.Info($"start listen {_queue} queue");
            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (ch, ea) =>
            {
                string uuid = "";
                try
                {
                    // received message  
                    var content = System.Text.Encoding.UTF8.GetString(ea.Body.ToArray());
                    JObject jsonContent = JObject.Parse(content);
                    uuid = jsonContent["uuid"].ToString();
                    string fileName = jsonContent["urlEncodedFileName"].ToString();
                    string extension = jsonContent["extension"].ToString();

                    // handle the received message  
                    Logger.Info($"recieve message with content: {content}");

                    string downloadPath = uuid + "/" + fileName + "." + extension;
                    string saveName = $"{uuid}/file.{extension}";

                    DocumentStorage.DeleteUuidFolder(uuid);
                    DocumentStorage.CreateUuidFolder(uuid);

                    DocumentStorage.DownloadSourceDocument(downloadPath, saveName);

                    // todo delete uuid folder in background job if failed
                    BackgroundJob.Enqueue<BackgroundDocumentProcessing>(bdp =>
                        bdp.Process(Path.Combine(DocumentStorage.ExtractDirectory, saveName), uuid));
                }
                catch (Exception e)
                {
                    Logger.Error(e);

                    if (uuid != "")
                    {
                        DocumentStorage.DeleteUuidFolder(uuid);

                        JObject payload = null;

                        payload = new JObject
                        {
                            new JProperty("success", false),
                            new JProperty("uuid", uuid)
                        };

                        var publisher = new Publisher();
                        try
                        {
                            publisher.Publish(payload);
                        }
                        finally
                        {
                            publisher.Dispose();
                        }
                    }
                }
                finally
                {
                    _channel.BasicAck(ea.DeliveryTag, false);
                }
            };

            consumer.Shutdown += OnConsumerShutdown;
            consumer.Registered += OnConsumerRegistered;
            consumer.Unregistered += OnConsumerUnregistered;
            consumer.ConsumerCancelled += OnConsumerConsumerCancelled;

            try
            {
                _channel.BasicConsume(_queue, false, consumer);
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
        }

        public void Dispose()
        {
            _channel.Close();
            _connection.Close();
        }
    }
}