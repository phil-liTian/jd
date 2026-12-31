using Raven.CacheClient;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.ClientApp.WebApi.Util
{
    public class RedisCacheBase : RedisCacheClient
    {
        private static readonly string connectionString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserTokenCache:ConnectionString"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserTokenCache:Database"];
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