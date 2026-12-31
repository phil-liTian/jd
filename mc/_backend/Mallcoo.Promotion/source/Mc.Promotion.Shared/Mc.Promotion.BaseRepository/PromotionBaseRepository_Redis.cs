using Mc.Promotion.BaseRepository;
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
    public class PromotionBaseRepository_Redis : RedisCacheClient
    {
        //此行为新加代码，必须显示指定一下序列化包，且在构造函数中传入
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        public PromotionBaseRepository_Redis() :
            base(DBConfigHelp.Promotion_Redis_Host, int.Parse(DBConfigHelp.Promotion_Redis_DB), serializer)
        {

        }
    }
}
