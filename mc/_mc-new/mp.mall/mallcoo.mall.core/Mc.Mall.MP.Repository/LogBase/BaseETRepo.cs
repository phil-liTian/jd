using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public interface IBaseETRepo
    {
        Task InsertAsync(BaseCommonEntity entity, long userID, string userName, DateTime? createTime = null, bool acknowledged = false);
        Task UpdateAsync(BaseCommonEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null, bool acknowledged = false);
        Task UpdateOne(BaseCommonEntity entity, BsonDocument entityold, long userID, string userName);
        Task<BaseCommonEntity> GetOne(long ID);
    }


    public class BaseETRepo<TEntity, TKey> : MallBase_OPLog_Repository_Mongo<TEntity, TKey>, IBaseETRepo
    where TEntity : BaseCommonEntity, IEntity<TKey>, new()
    {
        public Task InsertAsync(BaseCommonEntity entity, long userID, string userName, DateTime? createTime = null, bool acknowledged = false)
        {
            DateTime now = createTime.HasValue ? createTime.Value : DateTime.Now;
            entity.CreateTime = now;
            entity.CreatorID = userID;
            entity.Creator = userName;

            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            return InsertAsync(entity as TEntity, acknowledged);
        }

        public Task UpdateAsync(Expression<Func<TEntity, bool>> filterExp, TEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null, bool acknowledged = false)
        {
            DateTime now = updateTime.HasValue ? updateTime.Value : DateTime.Now;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            return UpdateAsync(filterExp, entity, entityold, acknowledged);
        }

        public Task UpdateAsync(BaseCommonEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null, bool acknowledged = false)
        {
            return UpdateAsync(t => t.ID == entity.ID, entity as TEntity, entityold, userID, userName, updateTime, acknowledged);
        }


        public Task UpdateOne(BaseCommonEntity entity, BsonDocument entityold, long userID, string userName)
        {
            try
            {
                if (entity.ID > 0)
                {
                    return UpdateAsync(entity, entityold, userID, userName);
                }
                else
                {
                    return InsertAsync(entity, userID, userName);
                }
            }catch(Exception ex)
            {
                ;
            }
            return InsertAsync(entity, userID, userName);
        }

        public async Task DeleteAsync(long ID, long userID, string userName)
        {
            var entity = await GetAsync(t => t.ID == ID && t.Status != Enum.Status.Deleted);
            if (entity == null)
            {
                return;
            }

            var entityold = entity.ToBsonDocument();
            entity.Status = Enum.Status.Deleted;
            await UpdateAsync(entity, entityold, userID, userName);
        }

        public async Task<BaseCommonEntity> GetOne(long ID)
        {
            return await GetAsync(t => t.ID == ID && t.Status != Status.Deleted);
        }
    }
}
