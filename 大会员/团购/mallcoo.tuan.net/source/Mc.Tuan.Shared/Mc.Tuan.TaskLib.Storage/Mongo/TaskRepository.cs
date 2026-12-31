
using MongoDB.Driver;
using System.Linq.Expressions;
using MallCoo.Framework.MongoDB;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Util;

namespace Mc.Tuan.TaskLib.Storage.Mongo
{
    public class TaskRepository : IDisposable
    {

        static string connString = GlobalConfigContainerUtil.Instance().MongoDB_Tuan.ConnString;
        static string dbName = "Tuan";

        Repository _rep = null;
        Repository Rep
        {
            get
            {
                if (_rep == null)
                {
                    lock (this)
                    {
                        if (_rep == null)
                            _rep = new Repository();
                    }
                }
                return _rep;
            }
        }
        RepositoryAsync _repAsync = null;
        RepositoryAsync RepAsync
        {
            get
            {
                if (_repAsync == null)
                {
                    lock (this)
                    {
                        if (_repAsync == null)
                            _repAsync = new RepositoryAsync();
                    }
                }
                return _repAsync;
            }
        }

        public void Dispose()
        {
        }

        public bool InsertTask(TaskEntity task, string collectionName)
        {
            try
            {
                if (string.IsNullOrEmpty(collectionName))
                    Rep.Insert(task, WriteConcern.Acknowledged);
                else
                    RepAsync.InsertTask(collectionName, task);
                return true;
            }
            catch (MongoDuplicateKeyException)
            {
                return true;
            }
            catch (MongoWriteException ex)
            {
                if (ex.WriteError != null && ex.WriteError.Code == 11000)//重复键错误
                    return true;
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> InsertTaskAsync(TaskEntity task, string collectionName)
        {
            try
            {
                if (string.IsNullOrEmpty(collectionName))
                    await RepAsync.InsertAsync(task, WriteConcern.Acknowledged);
                else
                    await RepAsync.InsertTaskAsync(collectionName, task);
                return true;
            }
            catch (MongoWriteException ex)
            {
                if (ex.WriteError != null && ex.WriteError.Code == 11000)//重复键错误
                    return true;
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<TaskEntity>> GetPreparedEntitysAsync(DateTime beginTime, DateTime endTime, int count, string collectionName = null)
        {
            if (string.IsNullOrEmpty(collectionName))
                return await RepAsync.GetListAsync(e => e.RunTime >= beginTime && e.RunTime < endTime && (e.ExpireTime == null || e.ExpireTime > beginTime) && !e.Expired, limit: count, sortExp: e => e.RunTime, sortType: SortType.Ascending);
            else
                return await RepAsync.GetTasksAsync(collectionName, e => e.RunTime >= beginTime && e.RunTime < endTime && (e.ExpireTime == null || e.ExpireTime > beginTime) && !e.Expired, limit: count, sortExp: e => e.RunTime, sortType: SortType.Ascending);
        }

        public  Task<TaskEntity> GetOneTask(string collectionName = null, int lockmins = 2)
        {
            return RepAsync.GetOne(collectionName, lockmins);
        }

        public void Delete(string id, string collectionName = null)
        {
            if (string.IsNullOrEmpty(collectionName))
                Rep.DeleteOne(id);
            else
                RepAsync.DeleteTask(collectionName, id);
        }

        public void DisposeTask(string id, string collectionName = null)
        {
            var builder = new UpdateDefinitionBuilder<TaskEntity>();
            var update = builder.Set(o => o.Expired, true).Set(o => o.RunTime, DateTime.Now);
            if (string.IsNullOrEmpty(collectionName))
                Rep.UpdateOne(o => o.ID == id, update);
            else
                RepAsync.UpdateTask(collectionName, o => o.ID == id, update);
        }

        public void FindOneAndDelete(string id, string collectionName=null)
        {
            TaskEntity entity;
            if (string.IsNullOrWhiteSpace(collectionName))
                entity = Rep.FindOneAndDelete(x => x.ID == id);
            else
                entity = Rep.Database.GetCollection<TaskEntity>(collectionName).FindOneAndDelete(x => x.ID == id);
            if (entity != null)
            {
                try
                {
                    Rep.Database.GetCollection<TaskEntity>("TaskEntityHistory").InsertOne(entity);
                }
                catch (Exception ex)
                {
                    entity.ID = entity.ID + "01";
                    Rep.Database.GetCollection<TaskEntity>("TaskEntityHistory").InsertOne(entity);
                    //
                }
            }
        }

        public void Retry(string id, DateTime runTime, List<string> errors = null, string collectionName = null)
        {
            var builder = new UpdateDefinitionBuilder<TaskEntity>();
            var update = builder.Set(o => o.RunTime, runTime).Inc(o => o.RetryCount, 1).Set(o => o.Errors, errors).Set(o=>o.Locked,false);
            if (string.IsNullOrEmpty(collectionName))
                Rep.UpdateOne(o => o.ID == id, update);
            else
                RepAsync.UpdateTask(collectionName, o => o.ID == id, update);
        }



        class Repository : MongoBaseRepository<TaskEntity, string>
        {
            public Repository() : base(connString, dbName) { }
        }

        class RepositoryAsync : MongoBaseRepository<TaskEntity, string>
        {
            Dictionary<string, IMongoCollection<TaskEntity>> _collections = new Dictionary<string, IMongoCollection<TaskEntity>>();

            public RepositoryAsync() :base(connString, dbName, null, null) { }

            public void InsertTask(string collectionName, TaskEntity entity)
            {
                var col = GetCollection(collectionName);
                col.InsertOne(entity);
            }

            public async Task InsertTaskAsync(string collectionName, TaskEntity entity)
            {
                var col = GetCollection(collectionName);
                await col.InsertOneAsync(entity);
            }

            public async Task<List<TaskEntity>> GetTasksAsync(string collectionName, Expression<Func<TaskEntity, bool>> filterExp = null, Expression<Func<TaskEntity, TaskEntity>> includeFieldExp = null, Expression<Func<TaskEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, int limit = 0, int skip = 0)
            {
                var col = GetCollection(collectionName);
                List<TaskEntity> result = null;
                FindOptions<TaskEntity, TaskEntity> options = null;
                if (includeFieldExp != null)
                {
                    options = new FindOptions<TaskEntity, TaskEntity>();
                    options.Projection = Projection.Expression(includeFieldExp);
                }
                if (sortExp != null)
                {
                    if (options == null) options = new FindOptions<TaskEntity, TaskEntity>();
                    if (sortType == SortType.Ascending)
                        options.Sort = Sort.Ascending(sortExp);
                    else
                        options.Sort = Sort.Descending(sortExp);
                }
                if (limit > 0)
                {
                    if (options == null) options = new FindOptions<TaskEntity, TaskEntity>();
                    options.Limit = limit;
                }
                if (skip > 0)
                {
                    if (options == null) options = new FindOptions<TaskEntity, TaskEntity>();
                    options.Skip = skip;
                }
                var datas = await col.FindAsync(filterExp, options);
                while (await datas.MoveNextAsync())
                {
                    if (result == null)
                        result = new List<TaskEntity>(datas.Current);
                    else
                        result.AddRange(datas.Current);
                }
                return result;
            }

            public void DeleteTask(string collectionName, string id)
            {
                var col = GetCollection(collectionName);
                col.DeleteOne(t => t.ID == id);
            }

            public void UpdateTask(string collectionName, Expression<Func<TaskEntity, bool>> filterExp, UpdateDefinition<TaskEntity> update)
            {
                var col = GetCollection(collectionName);
                col.UpdateOne(filterExp, update);
            }

            public Task<TaskEntity> GetOne(string collectionName = null, int lockmins = 2)
            {
                var time = DateTime.Now;
                Expression<Func<TaskEntity, bool>> filter = e =>
                    e.RunTime <= time &&
                    !e.Expired&&(!e.Locked||e.LockTime<=time||e.LockTime==null);
                var update = Update.Set(nameof(TaskEntity.Locked), true)
                    .Set(nameof(TaskEntity.LockTime), time.AddMinutes(lockmins));
                if (string.IsNullOrWhiteSpace(collectionName))
                {
                    return FindOneAndUpdateAsync(filter, update);
                }
                else
                {
                    return GetCollection(collectionName).FindOneAndUpdateAsync(filter, update);
                }
            }

            IMongoCollection<TaskEntity> GetCollection(string collectionName)
            {
                if (!_collections.ContainsKey(collectionName))
                {
                    lock (_collections)
                    {
                        if (!_collections.ContainsKey(collectionName))
                        {
                            _collections.Add(collectionName, base.Database.GetCollection<TaskEntity>(collectionName));
                        }
                    }
                }
                if (!_collections.ContainsKey(collectionName))
                    throw new Exception("get collection failed");
                return _collections[collectionName];
            }
        }
    }
}
