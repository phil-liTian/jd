using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Util
{
    public class RedisCacheService : RedisCacheClient
    {
        private static readonly string connectionString = ConfigurationManager.AppSettings["Cache_Home"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = ConfigurationManager.AppSettings["Cache_ClientUser_DB"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    db = int.Parse(dbStr);
                }
                return db;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public RedisCacheService() :
            base(connectionString, database)
        {
        }
    }
}
