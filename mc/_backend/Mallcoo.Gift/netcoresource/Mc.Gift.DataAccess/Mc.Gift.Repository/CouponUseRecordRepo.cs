using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class CouponUseRecordRepo : GiftBaseRepository_Mongo<CouponUseRecord, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponUseRecordRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 获取该日券使用张数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<long> GetCouponUseNumber(long mallID, long uid, DateTime createTime)
        {
            var filter = GetFilter(mallID, uid, createTime);
            return await CountAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<CouponUseRecord> GetFilter(long mallID, long uid, DateTime createTime)
        {
            List<FilterDefinition<CouponUseRecord>> filterList = new List<FilterDefinition<CouponUseRecord>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.UID == uid));
            filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Date));
            filterList.Add(Filter.Where(x => x.CreateTime < createTime.AddDays(1).Date));
            filterList.Add(Filter.Where(x => x.Status ==1));
            var filter = Filter.And(filterList);
            return filter;
        }
        /// <summary>
        /// 删除券使用记录
        /// </summary>
        /// <returns></returns>
        public async Task DeleteCouponUse(long mallId,long uid,long orderId) {
            var filter = Filter.Where(x => x.MallID == mallId & x.UID == uid & x.OrderId == orderId);
            var update = Builders<CouponUseRecord>.Update.Set(x => x.Status, -1);
              await UpdateManyAsync(filter, update);
        }
    } 
}
