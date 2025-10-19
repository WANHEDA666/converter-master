using System;
using System.Configuration;
using System.Text;
using Newtonsoft.Json.Linq;
using RabbitMQ.Client;

namespace Converter.Utils
{
    public class Publisher
    {
        protected static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        public void Dispose()
        {
            _connection.Close();
        }

        private readonly IConnection _connection;
        private readonly string _routingKey;
        private readonly string _exchange;

        public Publisher()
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
            _routingKey = config["rabbitMQRoutingKey"];
            _exchange = config["rabbitMQExchange"];

            _connection = factory.CreateConnection();
        }

        public void Publish(JObject jObjectPayload)
        {
            Publish(jObjectPayload.ToString());
        }

        public void Publish(string jsonPayload)
        {
            using (var channel = _connection.CreateModel())
            {
                try
                {
                    var body = Encoding.UTF8.GetBytes(jsonPayload);

                    channel.BasicPublish(
                        exchange: _exchange,
                        routingKey: _routingKey,
                        basicProperties: null,
                        body: body
                    );
                }
                finally
                {
                    channel.Close();
                }
            }
        }
    }
}