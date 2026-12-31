using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    public class UserLoginOffHistoryRepo : ClientUserBaseRepository_Mongo<UserLoginOffHistory, long>
    {
        #region 注销用户日志查询
        public async Task<Tuple<List<UserLoginOffHistory>, long>> GetTupleList(List<long> mallids, string mobile, DateTime? registerTimeStart, DateTime? registerTimeEnd, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, long? userid, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallids, mobile, registerTimeStart, registerTimeEnd, loginOffTimeStart, loginOffTimeEnd, userid, true);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);
            return new Tuple<List<UserLoginOffHistory>, long>(list, count);
        }

        private FilterDefinition<UserLoginOffHistory> GetFilter(List<long> mallids, string mobile, DateTime? registerTimeStart, DateTime? registerTimeEnd, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, long? uid, bool isEquserid = false)
        {
            List<FilterDefinition<UserLoginOffHistory>> filterList = new List<FilterDefinition<UserLoginOffHistory>>();

            if (mallids != null && mallids.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallids));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (registerTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.RegisterTime, registerTimeStart.Value));
            }
            if (registerTimeEnd.HasValue)
            {
                var endtime = registerTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.RegisterTime, endtime));
            }
            if (loginOffTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, loginOffTimeStart.Value));
            }
            if (loginOffTimeEnd.HasValue)
            {
                var endtime = loginOffTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }

            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UserID, uid.Value));
            }

            var filter = Filter.And(filterList);

            return filter;
        }
        #endregion

        /// <summary>
        /// 根据手机号查询用户注销记录
        /// </summary>
        /// <param name="projectType"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>

        public async Task<UserLoginOffHistory> GetByMobile(long projectType, string mobile)
        {
            var model = await GetAsync(t => t.ProjectType == projectType && t.Mobile == mobile && t.Status == Mall.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Descending);
            return model;
        }
    }
}
