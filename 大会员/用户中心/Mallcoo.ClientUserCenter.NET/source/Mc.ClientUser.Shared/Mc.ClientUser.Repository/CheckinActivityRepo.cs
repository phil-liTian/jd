#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mallcoo.BzLog.AOP;
using System.Linq.Expressions;
using MongoDB.Bson;

namespace Mc.ClientUser.Repository
{
    public class CheckinActivityRepo : ClientUserBase_OPLog_Repository_Mongo<CheckinActivity, long>
    {
        /// <summary>
        /// 用户积分历史列表（pager）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CheckinActivity>> GetList(long? mallId = null, string name = "", DateTime? startTime = null, DateTime? endTime = null, CheckInActivityStatus? status = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, name, startTime, endTime, status);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.UpdateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取用户积分历史Count
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId = null, string name = "", DateTime? startTime = null, DateTime? endTime = null, CheckInActivityStatus? status = null)
        {
            var filter = GetFilter(mallId: mallId, name: name, startTime: startTime, endTime: endTime, status: status);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<CheckinActivity> GetFilter(long? mallId = null, string name = "", DateTime? startTime = null, DateTime? endTime = null, CheckInActivityStatus? status = null)
        {
            List<FilterDefinition<CheckinActivity>> filterList = new List<FilterDefinition<CheckinActivity>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }
            if (!string.IsNullOrEmpty(name)&&name.Length>0)
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(name)));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CheckInActivityStatus, (CheckInActivityStatus)status));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
        [BzLogAdviceAsync(BzType = 46, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.CheckinActivity",IDFieldType =Mallcoo.BzLog.Enum.IDFieldType.Long)]
        public override async Task UpdateAsync(Expression<Func<CheckinActivity, bool>> filterExp, CheckinActivity entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
