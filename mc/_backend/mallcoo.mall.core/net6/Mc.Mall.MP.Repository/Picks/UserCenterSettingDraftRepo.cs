using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class UserCenterSettingDraftRepo : MallBase_OPLog_Repository_Mongo<UserCenterSettingDraft, long>
    {
        public async Task<List<UserCenterSettingDraft>> GetList(long mallID, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var filterList = new List<FilterDefinition<UserCenterSettingDraft>>();
            filterList.Add(Filter.Where(t => t.MallID == mallID));
            filterList.Add(Filter.Where(t => t.Status != Status.Deleted));
            var filter = Filter.And(filterList);

            SortDefinition<UserCenterSettingDraft> sort = null;
            switch (sf)
            {
                case "Name":
                    sort = sd == "desc" ? Sort.Descending(t => t.IsActive).Descending(t => t.SettingName) : Sort.Descending(t => t.IsActive).Ascending(t => t.SettingName);
                    break;
                case "UpdateTime":
                    sort = sd == "desc" ? Sort.Descending(t => t.IsActive).Descending(t => t.UpdateTime) : Sort.Descending(t => t.IsActive).Ascending(t => t.UpdateTime);
                    break;
                default:
                    sort = Sort.Descending(t => t.IsActive).Descending(t => t.UpdateTime);
                    break;
            }
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;


            var list = await GetListAsync(filter, sort: sort, limit: limit, skip: skip);
            return list;
        }

        /// <summary>
        /// 名称在商场内判重
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public Task<bool> ExistsName(long mallID, long ID, string name)
        {
            List<FilterDefinition<UserCenterSettingDraft>> filterList = new List<FilterDefinition<UserCenterSettingDraft>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.SettingName, name));
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            if (ID > 0)//编辑
            {
                filterList.Add(Filter.Ne(x => x.ID, ID));
            }
            var filter = Filter.And(filterList);

            return ExistsAsync(filter);
        }

        public async Task UpdateAsync(Expression<Func<UserCenterSettingDraft, bool>> filterExp, UserCenterSettingDraft entity, BsonDocument entityold, long userID, string userName)
        {
            DateTime now = DateTime.Now;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
