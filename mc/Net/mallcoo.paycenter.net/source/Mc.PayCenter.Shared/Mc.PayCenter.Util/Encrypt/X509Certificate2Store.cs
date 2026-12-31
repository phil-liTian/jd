using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Mc.PayCenter.Util.Encrypt
{
    public class X509Certificate2Store
    {
        static Dictionary<string, X509Certificate2> certList = new Dictionary<string, X509Certificate2>();
        static MD5 md5 = MD5.Create();
        static object @object = new object();

        static object hashObject = new object();

        public static X509Certificate2 GetX509Certificate2(byte[] certBytes, string pwd = null)
        {
            X509Certificate2 myCert = null;
            var hash = HashCert(certBytes, pwd);
            if (!certList.TryGetValue(hash, out myCert))
            {
                lock (@object)
                {
                    if (!certList.TryGetValue(hash, out myCert))
                    {
                        myCert = new X509Certificate2(certBytes, pwd, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);
                        certList.Add(hash, myCert);
                    }
                }
            }
            return myCert;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="certBytes"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        public static string HashCert(byte[] certBytes, string pwd)
        {
            lock (hashObject)
            {
                var bytes = md5.ComputeHash(certBytes);
                return BitConverter.ToString(bytes).Replace("-", "") + (pwd ?? "");
            }
        }

    }
}
