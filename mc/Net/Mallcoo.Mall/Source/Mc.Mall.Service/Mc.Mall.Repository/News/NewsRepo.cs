using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class NewsRepo : MallSPBaseRepository_Mongo<News, long>
    {
        #region 获取新闻公告列表
        /// <summary>
        /// 获取新闻公告列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<News>> GetList(int? PlatformID,DateTime? startTime,DateTime?endTime)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(News.Status), Status.Normal));
            if (PlatformID.HasValue) {
                filter = Filter.And(filter, Filter.Eq(nameof(News.PlatformID), PlatformID));
            }
            if (startTime.HasValue) {
                filter = Filter.And(filter, Filter.Gte(nameof(News.PubDateStart), startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(News.PubDateStart), endTime));
            }

            var dataList = await this.GetListAsync(filter: filter ,sort: Sort.Ascending(p => p.ID));

            return dataList;

        }
        #endregion

      
    }
}
