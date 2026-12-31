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
    /// <summary>
    /// 批量设置公共商品价格 比例记录 仓储
    /// </summary>
    public class PriceScaleRecordRepository : ShoppingMallBaseRepository_Mongo<PriceScaleRecord, string>
    {
        /// <summary>
        /// 获取指定商场最新一次设置的批量改价比例
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public PriceScaleRecord GetByMallID(long mallID, long channelID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ChannelID == channelID);
            var sort = Sort.Descending(x => x.ID);

            var record = base.Get(filter: filter, sort: sort);

            if (record == null)
            {
                record = new PriceScaleRecord() { MallID = mallID, ChannelID = channelID, Scale = 0 };
            }
            return record;
        }
    }
}
