using System.Collections.Specialized;
using System.Configuration;
using Amazon.S3;

namespace Converter.Utils
{
    public static class S3ClientFactory
    {
        public static AmazonS3Client Create()
        {
            NameValueCollection config = ConfigurationManager.AppSettings;
            return new AmazonS3Client(
                config["AwsKey"],
                config["AwsSecret"],
                clientConfig: new AmazonS3Config {ServiceURL = config["AwsS3EndPoint"]}
            );
        }
    }
}