using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// SMS消息
    /// </summary>
    public class SMSVCodeRepo : ClientUserBaseRepository_Mongo<SMSVCode, long>
    {
        /// <summary>
        /// 短信明细列表（pager）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<SMSVCode>> GetList(long? mallID,string mobile, DateTime? expTimeStart, DateTime? expTimeEnd,int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, mobile, expTimeStart, expTimeEnd);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }
        /// <summary>
        /// 获取短信明细列表Count
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, string mobile, DateTime? expTimeStart, DateTime? expTimeEnd)
        {
            var filter = GetFilter(mallID, mobile, expTimeStart, expTimeEnd);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 按ID+商场获取单条短信验证码
        /// 双条件查询：其他商场的记录查不到，天然防越权
        /// </summary>
        /// <param name="ID">短信验证码记录id</param>
        /// <param name="MallID">商场id</param>
        /// <returns>命中返回实体，未命中（含越权id）返回null</returns>
        public async Task<SMSVCode> GetByID(long ID, long MallID)
        {
            List<FilterDefinition<SMSVCode>> filterList = new List<FilterDefinition<SMSVCode>>();
            filterList.Add(Filter.Eq(x => x.ID, ID));
            filterList.Add(Filter.Eq(x => x.MallID, MallID));
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter);
            return list.FirstOrDefault();
        }

        public FilterDefinition<SMSVCode> GetFilter(long? mallID, string mobile, DateTime? expTimeStart, DateTime? expTimeEnd)
        {
            List<FilterDefinition<SMSVCode>> filterList = new List<FilterDefinition<SMSVCode>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (expTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, expTimeStart.Value));
            }
            if (expTimeEnd.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, expTimeEnd.Value));
            }
            
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
