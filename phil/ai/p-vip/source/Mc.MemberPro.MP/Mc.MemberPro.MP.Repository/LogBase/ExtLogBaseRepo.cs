using MallCoo.Framework.MongoDB;
using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using Repository.IEntity;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    public class ExtLogBaseRepoAsync<TEntity, TKey> : MemberProBaseRepositoryAsync_Mongo<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private readonly OperationLogRepo operationLogRepo;

        public ExtLogBaseRepoAsync(OperationLogRepo operationLogRepo)
        {
            this.operationLogRepo = operationLogRepo;
        }

        private Tuple<long, long, string, string> GetBaseInfo(TEntity entity)
        {
            string tablename = "";
            long MallID = 0;
            long UpdatorID = 0;
            string Updator = "";

            tablename = entity.GetType().Name;
            System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            var pinfomallid = properties.FirstOrDefault(t => t.Name == "MallID");

            if (pinfomallid != null)
            {
                var pv = pinfomallid.GetValue(entity);
                if (pv != null)
                {
                    MallID = (long)pv;
                }
            }
            var pinfoupdatorid = properties.FirstOrDefault(t => t.Name == "UpdatorID");
            if (pinfoupdatorid != null)
            {
                var pv = pinfoupdatorid.GetValue(entity);
                if (pv != null)
                {
                    UpdatorID = (long)pv;
                }
            }
            var pinfoupdator = properties.FirstOrDefault(t => t.Name == "Updator");
            if (pinfoupdator != null)
            {
                var pv = pinfoupdator.GetValue(entity);
                if (pv != null)
                {
                    Updator = (string)pv;
                }
            }

            return new Tuple<long, long, string, string>(MallID, UpdatorID, Updator, tablename);
        }

        public async Task InsertAsync(TEntity entity, bool acknowledged = false)
        {
            WriteConcern writeConcern = acknowledged ? WriteConcern.Acknowledged : null;
            await base.InsertAsync(entity, writeConcern: writeConcern);

            var baseInfo = GetBaseInfo(entity);
            OperationLog log = new OperationLog()
            {
                OperationType = 1,
                MallID = baseInfo.Item1,
                OperatingID = baseInfo.Item2,
                OperatingName = baseInfo.Item3,
                TableName = baseInfo.Item4,
                ContentAfter = entity.ToBsonDocument()
            };
            await operationLogRepo.InsertAsync(log);
        }

        public async Task UpdateAsync(Expression<Func<TEntity, bool>> filterExp, TEntity entity, BsonDocument entityold, bool acknowledged = false)
        {
            WriteConcern writeConcern = acknowledged ? WriteConcern.Acknowledged : null;
            await base.UpdateOneAsync(filterExp, entity, writeConcern: writeConcern);

            var baseInfo = GetBaseInfo(entity);
            OperationLog log = new OperationLog()
            {
                OperationType = 2,
                MallID = baseInfo.Item1,
                OperatingID = baseInfo.Item2,
                OperatingName = baseInfo.Item3,
                TableName = baseInfo.Item4,
                ContentAfter = entity.ToBsonDocument(),
                ContentBefore = entityold
            };
            await operationLogRepo.InsertAsync(log);
        }

        /// <summary>
        /// 修改多条数据
        /// </summary>
        /// <param name="filterExp">查询表达式</param>
        /// <param name="update">更新内容</param>
        /// <param name="mallID"></param>
        /// <param name="UpdatorID"></param>
        /// <param name="Updator"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public async Task UpdateManyAsync(Expression<Func<TEntity, bool>> filterExp, UpdateDefinition<TEntity> update, long mallID, long UpdatorID, string Updator, WriteConcern writeConcern = null)
        {
            var entityoldList = await GetListAsync(filterExp);

            await UpdateManyAsync(filterExp, update, writeConcern: writeConcern);

            if (entityoldList != null && entityoldList.Count > 0)
            {
                foreach (var entityold in entityoldList)
                {
                    //var entity = await base.FindOneAndUpdateAsync(filterExp: filterExp, update: update, writeConcern: writeConcern);

                    string tablename = "";
                    if (entityold != null)
                    {
                        tablename = entityold.GetType().Name;
                    }

                    OperationLog log = new OperationLog()
                    {
                        MallID = mallID,
                        OperatingID = UpdatorID,
                        OperatingName = Updator,
                        OperationType = 2,
                        TableName = tablename,
                        //ContentAfter = entityold.ToBsonDocument(),
                        ContentBefore = entityold.ToBsonDocument(),

                    };
                    await operationLogRepo.InsertAsync(log);
                }
            }
        }


        public async Task<TEntity> FindOneAndUpdateAsync(Expression<Func<TEntity, bool>> filterExp, Func<UpdateDefinitionBuilder<TEntity>, UpdateDefinition<TEntity>> updateExp, long mallID, long UpdatorID, string Updator, bool isUpsert = false, SortDefinition<TEntity> sort = null, WriteConcern writeConcern = null)
        {
            var entityold = await GetAsync(filterExp);

            var entity = await base.FindOneAndUpdateAsync(filterExp: filterExp, updateExp: updateExp, isUpsert: isUpsert, sort: sort, writeConcern: writeConcern);

            string tablename = "";
            if (entity != null)
            {
                tablename = entity.GetType().Name;
            }

            OperationLog log = new OperationLog()
            {
                MallID = mallID,
                OperatingID = UpdatorID,
                OperatingName = Updator,
                OperationType = 2,
                TableName = tablename,
                ContentAfter = entity.ToBsonDocument(),
                ContentBefore = entityold.ToBsonDocument(),

            };
            await operationLogRepo.InsertAsync(log);

            return entity;

        }

        public async Task<TEntity> FindOneAndUpdateAsync(Expression<Func<TEntity, bool>> filterExp, UpdateDefinition<TEntity> update, long mallID, long UpdatorID, string Updator, bool isUpsert = false, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, WriteConcern writeConcern = null)
        {
            var entityold = await GetAsync(filterExp);

            var entity = await base.FindOneAndUpdateAsync(filterExp, update, isUpsert, sortExp, sortType, writeConcern);

            string tablename = "";
            if (entity != null)
            {
                tablename = entity.GetType().Name;
            }

            OperationLog log = new OperationLog()
            {
                MallID = mallID,
                OperatingID = UpdatorID,
                OperatingName = Updator,
                OperationType = 2,
                TableName = tablename,
                ContentAfter = entity.ToBsonDocument(),
                ContentBefore = entityold.ToBsonDocument(),

            };
            await operationLogRepo.InsertAsync(log);

            return entity;
        }

        public async Task DeleteAsync(TKey id, TEntity entity)
        {
            await base.DeleteOneAsync(id);

            var baseInfo = GetBaseInfo(entity);
            OperationLog log = new OperationLog()
            {
                OperationType = 3,
                MallID = baseInfo.Item1,
                OperatingID = baseInfo.Item2,
                OperatingName = baseInfo.Item3,
                TableName = baseInfo.Item4,
                ContentBefore = entity.ToBsonDocument()
            };
            await operationLogRepo.InsertAsync(log);
        }

    }
}
