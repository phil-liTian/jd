using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 券使用记录
    /// </summary>
    public class CouponUseInfoRepository : MallSPBaseRepository_Mongo<CouponUseInfo, string>
    {
        /// <summary>
        /// 获取该日券使用张数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<long> GetCouponUseNumber(long mallID,long uid, DateTime createTime)
        {
            var filter = GetFilter(mallID, uid, createTime);
            return await CountAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<CouponUseInfo> GetFilter(long mallID, long uid, DateTime createTime)
        {
            List<FilterDefinition<CouponUseInfo>> filterList = new List<FilterDefinition<CouponUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.UID == uid));
            filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Date));
            filterList.Add(Filter.Where(x => x.CreateTime < createTime.AddDays(1).Date));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
