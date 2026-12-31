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
    public class IndexNavigatorDraftRepo : BaseETRepo<IndexNavigatorDraft, long>
    {
        public async Task DeleteAsync(Expression<Func<IndexNavigatorDraft, bool>> filterExp, long userID, string userName)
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

        public async Task<IndexNavigatorDraft> GetNavigatorDraftByID(long id)
        {
            var filter = Filter.Eq(nameof(IndexNavigatorDraft.ID),id);
            var projection = Projection.Include(nameof(IndexNavigatorDraft.SideBar)).Include(nameof(IndexNavigatorDraft.MallIDList)).Include(nameof(IndexNavigatorDraft.HasSideBar));
            return await base.GetAsync(filter: filter, projection: projection);
        }

        #region V2

        public async Task<IndexNavigatorDraft> GetNavigatorDraftByIDV2(long id)
        {
            var filter = Filter.Eq(nameof(IndexNavigatorDraft.ID), id);
            var projection = Projection.Include(nameof(IndexNavigatorDraft.SideBar)).Include(nameof(IndexNavigatorDraft.MallIDList)).Include(nameof(IndexNavigatorDraft.HasSideBar));
            return await base.GetAsync(filter: filter, projection: projection);
        }

        #endregion


    }
}
