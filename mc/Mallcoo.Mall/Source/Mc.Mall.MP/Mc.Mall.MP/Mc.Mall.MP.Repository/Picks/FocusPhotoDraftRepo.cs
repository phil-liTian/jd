using Mc.Mall.Entity;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class FocusPhotosDraftRepo : BaseETRepo<FocusPhotosDraft, long>
    {
        public async Task InsertAsync(FocusPhotosDraft entity, long userID, string userName)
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

        public async Task UpdateAsync(Expression<Func<FocusPhotosDraft, bool>> filterExp, FocusPhotosDraft entity, BsonDocument entityold, long userID, string userName)
        {
            DateTime now = DateTime.Now;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            await base.UpdateAsync(filterExp, entity, entityold);
        }

        public async Task DeleteAsync(Expression<Func<FocusPhotosDraft, bool>> filterExp, long userID, string userName)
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
    }
}
