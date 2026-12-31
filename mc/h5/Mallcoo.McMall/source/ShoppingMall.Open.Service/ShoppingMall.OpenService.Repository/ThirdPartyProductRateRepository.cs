using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.OpenService.Repository
{
    public class ThirdPartyProductRateRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyProductRate, string>
    {
        /// <summary>
        /// 获取该渠道价格的上浮比例
        /// </summary>
        /// <param name="channelID"></param>
        /// <returns></returns>
        public double GetByChannelID(long channelID)
        {
            var filter = Filter.Where(x => x.ChannelID == channelID);
            var sort = Sort.Descending(x => x.ID);

            var entity = base.Get(filter: filter, sort: sort);

            if (entity != null)
            {
                return entity.Scale;
            }

            return 20;
        }
    }
}
