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

    public class WeixinShareAppRepo : MallBase_OPLog_Repository_Mongo<WeixinShareApp, long>
    {
        public async Task InsertAsync(WeixinShareApp entity, long userID, string userName)
        {
            DateTime now = DateTime.Now;
            entity.CreateTime = now;
            entity.CreatorID = userID;
            entity.Creator = userName;

            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            await base.InsertAsync(entity);
        }

        public async Task UpdateAsync(Expression<Func<WeixinShareApp, bool>> filterExp, WeixinShareApp entity, BsonDocument entityold, long userID, string userName)
        {
            DateTime now = DateTime.Now;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            await base.UpdateAsync(filterExp, entity, entityold);
        }

        public async Task DeleteAsync(Expression<Func<WeixinShareApp, bool>> filterExp, long userID, string userName)
        {
            var entity = await GetAsync(filterExp);
            if (entity == null)
            {
                return;
            }
            var entityold = entity.ToBsonDocument();

            DateTime now = DateTime.Now;
            entity.Status = Enum.Status.Deleted;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            await base.UpdateAsync(filterExp, entity, entityold);
        }

        public Task<List<WeixinShareApp>> GetListAsync(long? mallID, long? appMallID, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, appMallID);

            SortDefinition<WeixinShareApp> sort = null;
            switch (sf)
            {
                case "_id":
                    sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
                    break;

                default:
                    sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
                    break;
            }

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        public Task<long> GetCount(long? mallID, long? appMallID)
        {
            var filter = GetListFilter(mallID, appMallID);
            return CountAsync(filter);
        }

        public Task<bool> Exists(long ID, long mallID)
        {
            List<FilterDefinition<WeixinShareApp>> filterList = new List<FilterDefinition<WeixinShareApp>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            if (ID > 0)//编辑
            {
                filterList.Add(Filter.Ne(x => x.ID, ID));
            }
            var filter = Filter.And(filterList);

            return ExistsAsync(filter);
        }

        /// <summary>
        /// 没有时返回自身
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetMasterMallID(long subMallID)
        {
            var model = await GetAsync(t => t.MallID == subMallID && t.Status == Status.Normal);
            return model != null ? model.AppMallID : subMallID;
        }

        FilterDefinition<WeixinShareApp> GetListFilter(long? mallID, long? appMallID)
        {
            List<FilterDefinition<WeixinShareApp>> filterList = new List<FilterDefinition<WeixinShareApp>>();
            filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (appMallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.AppMallID, appMallID.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
