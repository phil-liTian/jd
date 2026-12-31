using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Bson;
using Repository.IEntity;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    public interface IBaseETRepo<TEntity> where TEntity : BaseMallEntity
    {
        Task InsertAsync(TEntity entity, long userID, string userName, DateTime? createTime = null);
        Task UpdateAsync(TEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null);
        Task UpdateOne(TEntity entity, BsonDocument entityold, long userID, string userName);
        Task<TEntity> GetOne(long ID);
    }


    public class BaseETRepo<TEntity, TKey> : LogBaseRepoAsync<TEntity, TKey>, IBaseETRepo<TEntity>
    where TEntity : BaseMallEntity, IEntity<TKey>, new()
    {
        public BaseETRepo(OperationLogRepo operationLogRepo) : base(operationLogRepo)
        {
        }

        public Task InsertAsync(TEntity entity, long userID, string userName, DateTime? createTime = null)
        {
            DateTime now = createTime.HasValue ? createTime.Value : DateTime.Now;
            entity.CreateTime = now;
            entity.CreatorID = userID;
            entity.Creator = userName;

            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            return InsertAsync(entity as TEntity);
        }

        public Task UpdateAsync(Expression<Func<TEntity, bool>> filterExp, TEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null)
        {
            DateTime now = updateTime.HasValue ? updateTime.Value : DateTime.Now;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            return UpdateAsync(filterExp, entity, entityold);
        }

        public Task UpdateAsync(TEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null)
        {
            return UpdateAsync(t => t.ID == entity.ID, entity as TEntity, entityold, userID, userName, updateTime);
        }


        public Task UpdateOne(TEntity entity, BsonDocument entityold, long userID, string userName)
        {
            if (entity.ID > 0)
            {
                return UpdateAsync(entity, entityold, userID, userName);
            }
            else
            {
                return InsertAsync(entity, userID, userName);
            }
        }

        public async Task DeleteAsync(long ID, long userID, string userName)
        {
            var entity = await GetAsync(t => t.ID == ID && t.Del == false);
            if (entity == null)
            {
                return;
            }

            var entityold = entity.ToBsonDocument();
            entity.Del = true;
            await UpdateAsync(entity, entityold, userID, userName);
        }

        public async Task<TEntity> GetOne(long ID)
        {
            return await GetAsync(t => t.ID == ID && t.Del == false);
        }
    }

    public interface IBaseETCommonRepo<TEntity> where TEntity : BaseMallCommonEntity
    {
        Task InsertAsync(TEntity entity, long userID, string userName, DateTime? createTime = null);
        Task UpdateAsync(TEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null);
        Task UpdateOne(TEntity entity, BsonDocument entityold, long userID, string userName);
        Task<TEntity> GetOne(long ID);
    }

    public class BaseETCommonRepo<TEntity, TKey> : LogBaseRepoAsync<TEntity, TKey>, IBaseETCommonRepo<TEntity>
    where TEntity : BaseMallCommonEntity, IEntity<TKey>, new()
    {
        public BaseETCommonRepo(OperationLogRepo operationLogRepo) : base(operationLogRepo)
        {
        }

        public async Task InsertAsync(TEntity entity, long userID, string userName, DateTime? createTime = null)
        {
            DateTime now = createTime.HasValue ? createTime.Value : DateTime.Now;
            entity.CreateTime = now;
            entity.CreatorID = userID;
            entity.Creator = userName;

            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            if (entity.ID <= 0)
            {
                await base.CreateIncIDAsync(entity as TEntity);
            }

            await InsertAsync(entity as TEntity);
        }

        public Task UpdateAsync(Expression<Func<TEntity, bool>> filterExp, TEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null)
        {
            DateTime now = updateTime.HasValue ? updateTime.Value : DateTime.Now;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            return UpdateAsync(filterExp, entity, entityold);
        }

        public Task UpdateAsync(TEntity entity, BsonDocument entityold, long userID, string userName, DateTime? updateTime = null)
        {
            return UpdateAsync(t => t.ID == entity.ID, entity as TEntity, entityold, userID, userName, updateTime);
        }


        public Task UpdateOne(TEntity entity, BsonDocument entityold, long userID, string userName)
        {
            if (entity.ID > 0)
            {
                return UpdateAsync(entity, entityold, userID, userName);
            }
            else
            {
                return InsertAsync(entity, userID, userName);
            }
        }

        public async Task DeleteAsync(long ID, long userID, string userName)
        {
            var entity = await GetAsync(t => t.ID == ID && t.Del == false);
            if (entity == null)
            {
                return;
            }

            var entityold = entity.ToBsonDocument();
            entity.Del = true;
            await UpdateAsync(entity, entityold, userID, userName);
        }

        public async Task<TEntity> GetOne(long ID)
        {
            return await GetAsync(t => t.ID == ID && t.Del == false);
        }
    }
}
