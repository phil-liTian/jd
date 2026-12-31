using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Cache
{
    public class CacheBase : RedisCacheClient
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Cache_ClientUser"];

        public CacheBase() :  base(connectionString)
        {
        }
    }
}
