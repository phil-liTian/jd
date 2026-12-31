using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 活动优惠redis
    /// </summary>
    public class PromotionBaseRepository_Redis:RedisCacheClient
    {
        private static readonly string Promotion_Redis_Host = System.Configuration.ConfigurationManager.AppSettings["Promotion_Redis_Host"];
        private static readonly int Promotion_Redis_DB = int.Parse(System.Configuration.ConfigurationManager.AppSettings["Promotion_Redis_DB"]);
        //private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.NewtonsoftJson);
        public PromotionBaseRepository_Redis() : 
            base(Promotion_Redis_Host, Promotion_Redis_DB)
        {

        }
    }
}
