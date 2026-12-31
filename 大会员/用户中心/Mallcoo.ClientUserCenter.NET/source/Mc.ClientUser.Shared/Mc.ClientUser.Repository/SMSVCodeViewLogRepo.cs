using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// SMS验证码单条查看日志
    /// </summary>
    public class SMSVCodeViewLogRepo : ClientUserBaseRepository_Mongo<SMSVCodeViewLog, long>
    {
        /// <summary>
        /// 查看日志列表（pager），按查看时间倒序
        /// mallID 必传：双层防越权（MallPermission 过滤器 + 此处数据过滤）的数据层一侧
        /// </summary>
        /// <param name="mallID">商场id，必传</param>
        /// <param name="operator">操作人姓名，精确匹配，空则不过滤</param>
        /// <param name="mobile">被查看记录的手机号码，精确匹配，空则不过滤</param>
        /// <param name="viewTimeStart">查看时间起</param>
        /// <param name="viewTimeEnd">查看时间止</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页大小</param>
        /// <returns>查看日志列表</returns>
        public async Task<List<SMSVCodeViewLog>> GetList(long mallID, string @operator,
            string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd,
            int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, @operator, mobile, viewTimeStart, viewTimeEnd);
            var list = await GetListAsync(filter, null,
                Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取查看日志列表Count
        /// </summary>
        /// <param name="mallID">商场id，必传</param>
        /// <param name="operator">操作人姓名，精确匹配，空则不过滤</param>
        /// <param name="mobile">被查看记录的手机号码，精确匹配，空则不过滤</param>
        /// <param name="viewTimeStart">查看时间起</param>
        /// <param name="viewTimeEnd">查看时间止</param>
        /// <returns>总数</returns>
        public async Task<long> GetCount(long mallID, string @operator,
            string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd)
        {
            var filter = GetFilter(mallID, @operator, mobile, viewTimeStart, viewTimeEnd);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 组装过滤条件，MallID 无条件 Eq 过滤（防越权）
        /// </summary>
        private FilterDefinition<SMSVCodeViewLog> GetFilter(long mallID, string @operator,
            string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd)
        {
            List<FilterDefinition<SMSVCodeViewLog>> filterList = new List<FilterDefinition<SMSVCodeViewLog>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (!string.IsNullOrEmpty(@operator))
            {
                filterList.Add(Filter.Eq(x => x.Operator, @operator));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (viewTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, viewTimeStart.Value));
            }
            if (viewTimeEnd.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, viewTimeEnd.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
