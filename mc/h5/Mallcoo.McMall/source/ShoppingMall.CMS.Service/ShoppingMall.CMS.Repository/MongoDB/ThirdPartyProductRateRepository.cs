using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    ///第三方价格上浮比例 仓储
    /// </summary>
    public class ThirdPartyProductRateRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyProductRate, string>
    {
       /// <summary>
       /// 获取该渠道价格的上浮比例
       /// </summary>
       /// <param name="channelID"></param>
       /// <returns></returns>
        public ThirdPartyProductRate GetByChannelID(long channelID)
        {
            var filter = Filter.Where(x=>x.ChannelID == channelID);
            var sort = Sort.Descending(x => x.ID);

            return base.Get(filter: filter, sort: sort);
        }
    }
}
