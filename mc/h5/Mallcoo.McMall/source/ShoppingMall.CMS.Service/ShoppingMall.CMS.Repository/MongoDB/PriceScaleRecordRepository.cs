using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Repository.MongoDB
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
        public PriceScaleRecord GetByMallID(long mallID, long channelID, ScaleType scaleType)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ChannelID == channelID && x.ScaleType == scaleType);
            var sort = Sort.Descending(x => x.ID);

            return base.Get(filter: filter, sort: sort);
        }
        public List<PriceScaleRecord> GetByMallID(long mallID, long channelID)
        {
            var data = new List<PriceScaleRecord>();
            var filter = Filter.Where(x => x.MallID == mallID && x.ChannelID == channelID);
            var sort = Sort.Descending(x => x.ID);
            var project = Projection.Include(x => x.ScaleType).Include(x => x.Scale).Include(x => x.ChannelID).Include(x => x.CreateTime).Include(x => x.UpdateTime);
            var list = base.GetList(filter: filter, sort: sort);
            data.Add(list.Where(x => x.ScaleType == ScaleType.Point).OrderByDescending(x => x.CreateTime).FirstOrDefault() ?? new PriceScaleRecord
            {
                ChannelID = channelID,
                ScaleType = ScaleType.Point,
                Scale=0
            });
            data.Add(list.Where(x => x.ScaleType == ScaleType.Point).OrderByDescending(x => x.UpdateTime).FirstOrDefault() ?? new PriceScaleRecord
            {
                ChannelID = channelID,
                ScaleType = ScaleType.SumPrice,
                Scale = 0
            });
            return data;
        }

        public List<PriceScaleRecord> GetListByChannelID(long mallID, List<long> channelID, ScaleType scaleType)
        {
            var filter = Filter.Where(x => x.MallID == mallID && channelID.Contains(x.ChannelID)&&x.ScaleType== scaleType);
            var sort = Sort.Descending(x => x.ID);
            var project = Projection.Include(x => x.ScaleType).Include(x => x.Scale).Include(x => x.ChannelID).Include(x=>x.CreateTime).Include(x=>x.UpdateTime);
            return base.GetList(filter: filter, sort: sort);
        }
    }
}
