using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Converter.Utils
{
    public static class Helper
    {
        public static string CreateCheckSum(string filepath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filepath))
                {
                    return BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", "").ToLower();
                }
            }
        }
    }
}