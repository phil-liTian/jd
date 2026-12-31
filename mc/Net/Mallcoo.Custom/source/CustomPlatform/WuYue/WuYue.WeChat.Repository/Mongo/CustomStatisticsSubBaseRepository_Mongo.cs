using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;

namespace WuYue.WeChat.Repository.Mongo
{
    /// <summary>
    /// 定制站点-订阅号统计
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CustomStatisticsSubBaseRepository_Mongo<TEntity, TKey> : StatisticsBaseRepository_Mongo<TEntity, TKey>
        where TEntity : BaseWeChatStatisticsEntity<TKey>, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Custom"].ConnectionString;
        private static readonly string dbName = "SP_Custom";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomStatisticsSubBaseRepository_Mongo(string dbName = "SP_Custom", string collectionName = null)
            : base(connString, dbName, collectionName, null, null, sequence)
        {

        }

        public override Task<List<TEntity>> GetListAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            ////订阅号数据
            //filter = Filter.And(filter, Filter.Where(o => o.WeChatType == 1));
            return base.GetListAsync(filter, projection, sort, limit, skip, hint, readPreference);
        }

        public override Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filterExp = null, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            ////订阅号数据
            //Expression<Func<TEntity, bool>> exp = o => o.WeChatType == 1;
            //var inv = Expression.Invoke(exp, filterExp.Parameters.Cast<Expression>());
            //filterExp = Expression.Lambda<Func<TEntity, bool>>(Expression.And(exp.Body, inv), exp.Parameters);
            return base.GetListAsync(filterExp, includeFieldExp, sortExp, sortType, limit, skip, hint, readPreference);
        }

        #region 新增/修改记录
        public virtual async Task Save(TEntity entity)
        {
            entity.CreateTime = DateTime.Now;
            if (await ExistsAsync(o => o.MallID == entity.MallID && o.Date == entity.Date && o.WeChatType == entity.WeChatType))
            {
                //更新
                await UpdateOneAsync(entity);
            }
            else
            {
                //新增
                await InsertAsync(entity);
            }
        }
        public virtual async Task SaveSub(TEntity entity)
        {
            entity.CreateTime = DateTime.Now;
           
                //更新
                await InsertAsync(entity);
           
        }

        public virtual async Task UpdateOneAsync(TEntity entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.Date == entity.Date && o.WeChatType == entity.WeChatType), UpdateOneSet(entity));
        }

        public virtual UpdateDefinition<TEntity> UpdateOneSet(TEntity entity)
        {
            throw new NotImplementedException();
        }
        #endregion

    }
    public class CustomStatisticsWeeklyAndMonthlyBaseRepository_Mongo<TEntity, TKey> : CustomStatisticsSubBaseRepository_Mongo<TEntity, TKey>
        where TEntity : BaseWeChatStatisticsEntity<TKey>, IEntity<TKey>, new()
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomStatisticsWeeklyAndMonthlyBaseRepository_Mongo(string dbName = "SP_Custom", string collectionName = null)
            : base(dbName, collectionName)
        {

        }

        /// <summary>
        /// 将日表的数据合并后保存
        /// </summary>
        /// <param name="entitys"></param>
        /// <returns></returns>
        public virtual async Task SaveByDailys(IEnumerable<TEntity> entitys)
        {
            if (entitys != null && entitys.Count() > 0)
            {
                entitys = entitys.OrderBy(o => o.Date);
                TEntity entity = new TEntity();
                var first = entitys.First();
                entity.ID = first.ID;
                entity.MallID = first.MallID;
                entity.Date = first.Date;
                entity.CreateTime = DateTime.Now;
                entity.WeChatType = first.WeChatType;
                foreach (var item in entitys)
                {
                    CountDailyData(ref entity, item);
                }
                await Save(entity);
            }
            else
            {
                throw new NullReferenceException("传入的日表数据集合没有数据");
            }
        }
        public virtual async Task SaveArticleByDailys(IEnumerable<TEntity> entitys)
        {
            if (entitys != null && entitys.Count() > 0)
            {
                entitys = entitys.OrderByDescending(o => o.Date);
                TEntity entity = new TEntity();
                var first = entitys.First();
                entity.ID = first.ID;
                entity.MallID = first.MallID;
                entity.Date = first.Date;
                entity.CreateTime = DateTime.Now;
                entity.WeChatType = first.WeChatType;
                
                foreach (var item in entitys)
                {
                    CountDailyData(ref entity, item);
                }
                await Save(entity);
            }
            else
            {
                throw new NullReferenceException("传入的日表数据集合没有数据");
            }
        }
        public virtual void CountDailyData(ref TEntity refEntity, TEntity entity)
        {
            throw new NotImplementedException();
        }
    }

}
