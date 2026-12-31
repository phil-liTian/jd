using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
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
    public interface IPageRepo
    {
        Task UpdateOne(IndexPage entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null, bool acknowledged = false);
        Task<IndexPage> GetOne(long ID);
        Task<IndexPage> GetAsync(long mallID, PlatForm platForm, PageType pageType);
    }

    public class IndexPageRepo : BaseETRepo<IndexPage, long>, IPageRepo
    {
        public Task<IndexPage> GetAsync(long mallID, PlatForm platForm, PageType pageType)
        {
            return GetAsync(t => t.MallID == mallID && t.PlatForm == platForm && t.PageType == pageType && t.Status == Status.Normal);
        }
        public Task<IndexPage> GetAsync(long mallID, PlatForm platForm, PageType pageType,string appId)
        {
            List<FilterDefinition<IndexPage>> filterList = new List<FilterDefinition<IndexPage>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.PlatForm, platForm));
            filterList.Add(Filter.Eq(x => x.PageType, pageType));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));
            if (string.IsNullOrEmpty(appId))
            {
                filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.AppId)));
            }
            else {
                filterList.Add(Filter.Eq(x => x.AppId, appId));
            }
            var filter = Filter.And(filterList);
            return GetAsync(filter:filter);
        }
        public new async Task<IndexPage> GetOne(long ID)
        {
            return await GetAsync(t => t.ID == ID && t.Status != Status.Deleted);
        }

        public Task UpdateOne(IndexPage entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null, bool acknowledged = false)
        {
            if (entity.ID > 0)
            {
                return UpdateAsync(entity, entityold, userID, userName, updateTime, acknowledged);
            }
            else
            {
                return InsertAsync(entity, userID, userName, updateTime, acknowledged);
            }
        }
    }
}
