using MongoDB.Bson;
using MongoDB.Driver;
using Repository.IEntity;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
using System;
using System.Linq.Expressions;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public abstract class ShoppingMallBaseLogRepository_Mongo<TEntity, TKey> : ShoppingMallBaseRepository_Mongo<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        #region private
        /// <summary>
        /// 实体变更日志仓储
        /// </summary>
        private OperationLogRepo operationLogRepo => RepositoryContainer.Resolve<OperationLogRepo>();

        /// <summary>
        /// 记录操作日志
        /// </summary>
        /// <param name="operationType">操作类型（1新增,2修改,3删除）</param>
        private void AddLog(int operationType, TEntity entity, BsonDocument bsonOld)
        {
            operationLogRepo.AddLog(operationType, entity, bsonOld);
        }

        #endregion


        public void InsertOne(TEntity entity, WriteConcern writeConcern = null)
        {
            base.Insert(entity, writeConcern);

            AddLog(1, entity, null);
        }

        public void UpdateOne(Expression<Func<TEntity, bool>> filterExp, TEntity entity, BsonDocument oldBson, bool isUpsert = false, WriteConcern writeConcern = null)
        {
            base.UpdateOne(filterExp, entity, isUpsert, writeConcern);

            AddLog(2, entity, oldBson);
        }

        public new TEntity FindOneAndUpdate(Expression<Func<TEntity, bool>> filterExp, Func<UpdateDefinitionBuilder<TEntity>, UpdateDefinition<TEntity>> updateExp, bool isUpsert = false, SortDefinition<TEntity> sort = null, WriteConcern writeConcern = null)
        {
            var entityold = Get(filterExp);
            var entity = base.FindOneAndUpdate(filterExp: filterExp, updateExp: updateExp, isUpsert: isUpsert, sort: sort, writeConcern: writeConcern);

            if (entity != null)
            {
                AddLog(2, entity, entityold?.ToBsonDocument());
            }

            return entity;
        }

        public void Delete(TKey id, TEntity entity)
        {
            base.DeleteOne(id);

            AddLog(3, entity, entity.ToBsonDocument());
        }
    }
}
