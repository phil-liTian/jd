using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.ClientApp.API.HostCore.Util
{
    public class RedisCacheBase : RedisCacheClient
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Cache_ClientUser"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = System.Configuration.ConfigurationManager.AppSettings["Cache_ClientUser_DB"];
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
        public RedisCacheBase() :
            base(connectionString, database)
        {
        }
    }

}