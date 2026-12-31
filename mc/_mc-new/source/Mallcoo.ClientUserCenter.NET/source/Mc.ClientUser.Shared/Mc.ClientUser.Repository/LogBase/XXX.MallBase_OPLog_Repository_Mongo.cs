//using MallCoo.Framework.MongoDB;
//using Mc.ClientUser.BaseRepository.Mongo;
//using Mc.Mall.Entity;
//using MongoDB.Bson;
//using MongoDB.Driver;
//using MongoDB.Repository;
//using Repository.IEntity;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Linq.Expressions;
//using System.Text;
//using System.Threading.Tasks;

//namespace Mc.ClientUser.Repository
//{
//    /// <summary>
//    /// 基础信息库
//    /// </summary>
//    /// <typeparam name="TEntity"></typeparam>
//    /// <typeparam name="TKey"></typeparam>
//    public class MallBase_OPLog_Repository_Mongo<TEntity, TKey> : MallBaseRepository_Mongo<TEntity, TKey>
//        where TEntity : class, IEntity<TKey>, new()
//    {
//        private OperationLogRepo operationLogRepo
//        {
//            get
//            {
//                return MongoDB.Repository.RepositoryContainer.Resolve<OperationLogRepo>();
//            }
//        }


//        public async Task InsertAsync(TEntity entity)
//        {
//            await base.InsertAsync(entity);

//            string tablename = "";
//            long MallID = 0;
//            long UpdatorID = 0;
//            string Updator = "";
//            tablename = entity.GetType().Name;
//            System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
//            var pinfomallid = properties.FirstOrDefault(t => t.Name == "MallID");

//            if (pinfomallid != null)
//            {
//                var pv = pinfomallid.GetValue(entity);
//                if (pv != null)
//                {
//                    MallID = (long)pv;
//                }
//            }
//            var pinfoupdatorid = properties.FirstOrDefault(t => t.Name == "UpdatorID");
//            if (pinfoupdatorid != null)
//            {
//                var pv = pinfoupdatorid.GetValue(entity);
//                if (pv != null)
//                {
//                    UpdatorID = (long)pv;
//                }
//            }
//            var pinfoupdator = properties.FirstOrDefault(t => t.Name == "Updator");
//            if (pinfoupdator != null)
//            {
//                var pv = pinfoupdator.GetValue(entity);
//                if (pv != null)
//                {
//                    Updator = (string)pv;
//                }
//            }

//            OperationLog log = new OperationLog()
//            {
//                MallID = MallID,
//                OperatingID = UpdatorID,
//                OperatingName = Updator,
//                OperationType = 1,
//                TableName = tablename,
//                ContentAfter = entity.ToBsonDocument()
//            };
//            await operationLogRepo.InsertAsync(log);
//        }

//        public async Task UpdateAsync(Expression<Func<TEntity, bool>> filterExp, TEntity entity, BsonDocument entityold)
//        {
//            await base.UpdateOneAsync(filterExp, entity);
//            string tablename = "";
//            long MallID = 0;
//            long UpdatorID = 0;
//            string Updator = "";
//            tablename = entity.GetType().Name;
//            System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
//            var pinfomallid = properties.FirstOrDefault(t => t.Name == "MallID");

//            if (pinfomallid != null)
//            {
//                var pv = pinfomallid.GetValue(entity);
//                if (pv != null)
//                {
//                    MallID = (long)pv;
//                }
//            }
//            var pinfoupdatorid = properties.FirstOrDefault(t => t.Name == "UpdatorID");
//            if (pinfoupdatorid != null)
//            {
//                var pv = pinfoupdatorid.GetValue(entity);
//                if (pv != null)
//                {
//                    UpdatorID = (long)pv;
//                }
//            }
//            var pinfoupdator = properties.FirstOrDefault(t => t.Name == "Updator");
//            if (pinfoupdator != null)
//            {
//                var pv = pinfoupdator.GetValue(entity);
//                if (pv != null)
//                {
//                    Updator = (string)pv;
//                }
//            }

//            OperationLog log = new OperationLog()
//            {
//                MallID = MallID,
//                OperatingID = UpdatorID,
//                OperatingName = Updator,
//                OperationType = 2,
//                TableName = tablename,
//                ContentAfter = entity.ToBsonDocument(),
//                ContentBefore = entityold
//            };
//            await operationLogRepo.InsertAsync(log);
//        }

//        public async Task<TEntity> FindOneAndUpdateAsync(Expression<Func<TEntity, bool>> filterExp, Func<UpdateDefinitionBuilder<TEntity>, UpdateDefinition<TEntity>> updateExp, long mallID, long UpdatorID, string Updator, bool isUpsert = false, SortDefinition<TEntity> sort = null, WriteConcern writeConcern = null)
//        {
//            var entityold = await GetAsync(filterExp);

//            var entity = await base.FindOneAndUpdateAsync(filterExp:filterExp, updateExp:updateExp,isUpsert: isUpsert,sort:sort, writeConcern: writeConcern);

//            string tablename = "";
//            if (entity != null)
//            {
//                tablename = entity.GetType().Name;
//            }

//            OperationLog log = new OperationLog()
//            {
//                MallID = mallID,
//                OperatingID = UpdatorID,
//                OperatingName = Updator,
//                OperationType = 2,
//                TableName = tablename,
//                ContentAfter = entity.ToBsonDocument(),
//                ContentBefore = entityold.ToBsonDocument(),

//            };
//            await operationLogRepo.InsertAsync(log);

//            return entity;

//        }

//        public async Task<TEntity> FindOneAndUpdateAsync(Expression<Func<TEntity, bool>> filterExp, UpdateDefinition<TEntity> update, long mallID, long UpdatorID, string Updator, bool isUpsert = false, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, WriteConcern writeConcern = null)
//        {
//            var entityold = await GetAsync(filterExp);

//            var entity = await base.FindOneAndUpdateAsync(filterExp, update,isUpsert, sortExp,sortType, writeConcern);

//            string tablename = "";
//            if (entity != null)
//            {
//                tablename = entity.GetType().Name;
//            }

//            OperationLog log = new OperationLog()
//            {
//                MallID = mallID,
//                OperatingID = UpdatorID,
//                OperatingName = Updator,
//                OperationType = 2,
//                TableName = tablename,
//                ContentAfter = entity.ToBsonDocument(),
//                ContentBefore = entityold.ToBsonDocument(),

//            };
//            await operationLogRepo.InsertAsync(log);

//            return entity;
//        }

//        public async Task DeleteAsync(TKey id, TEntity entity)
//        {
//            await base.DeleteOneAsync(id);
//            string tablename = "";
//            long MallID = 0;
//            long UpdatorID = 0;
//            string Updator = "";
//            tablename = entity.GetType().Name;
//            System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
//            var pinfomallid = properties.FirstOrDefault(t => t.Name == "MallID");

//            if (pinfomallid != null)
//            {
//                var pv = pinfomallid.GetValue(entity);
//                if (pv != null)
//                {
//                    MallID = (long)pv;
//                }
//            }
//            var pinfoupdatorid = properties.FirstOrDefault(t => t.Name == "UpdatorID");
//            if (pinfoupdatorid != null)
//            {
//                var pv = pinfoupdatorid.GetValue(entity);
//                if (pv != null)
//                {
//                    UpdatorID = (long)pv;
//                }
//            }
//            var pinfoupdator = properties.FirstOrDefault(t => t.Name == "Updator");
//            if (pinfoupdator != null)
//            {
//                var pv = pinfoupdator.GetValue(entity);
//                if (pv != null)
//                {
//                    Updator = (string)pv;
//                }
//            }

//            OperationLog log = new OperationLog()
//            {
//                MallID = MallID,
//                OperatingID = UpdatorID,
//                OperatingName = Updator,
//                OperationType = 3,
//                TableName = tablename,
//                ContentBefore = entity.ToBsonDocument(),

//            };
//            await operationLogRepo.InsertAsync(log);

//        }
//    }
//}
