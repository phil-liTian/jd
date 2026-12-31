using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Wrappers;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Base
{
    public class BaseRepository<TEntity, TKey> : CustomBaseRepository_Mongo<TEntity, TKey>
        where TEntity : BaseMPEntity, IEntity<TKey>, new()
    {
        public virtual async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> filterExp, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, bool? isDel = null)
        {
            if (isDel.HasValue)
            {
                Expression<Func<TEntity, bool>> baseWhere = o => o.IsDel == isDel.Value;
                filterExp = filterExp.And(baseWhere);
            }
            return await base.GetAsync(filterExp, includeFieldExp, sortExp, sortType);
        }
        public virtual async Task<TEntity> GetAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, bool? isDel = null)
        {
            if (isDel.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsDel, isDel.Value));
            }
            return await base.GetAsync(filter, projection, sort);
        }

        public virtual async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filterExp = null, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, int limit = 0, int skip = 0, bool? isDel = null)
        {
            if (isDel.HasValue)
            {
                Expression<Func<TEntity, bool>> baseWhere = o => o.IsDel == isDel.Value;
                filterExp = filterExp.And(baseWhere);
            }
            return await base.GetListAsync(filterExp, includeFieldExp, sortExp, sortType, limit, skip);
        }
        public virtual async Task<List<TEntity>> GetListAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null, bool? isDel = null)
        {
            if (isDel.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsDel, isDel.Value));
            }
            return await base.GetListAsync(filter, projection, sort, limit, skip, hint, readPreference);
        }

        //public virtual async Task<List<TEntity>> GetListAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, int limit = 0, int skip = 0, bool? isDel = null)
        //{
        //    if (isDel.HasValue)
        //    {
        //        filter = Filter.And(filter, Filter.Where(o => o.IsDel == isDel.Value));
        //    }
        //    return await base.GetListAsync(filter, projection, sort, limit, skip);
        //}
        public virtual async Task Delete(TEntity entity)
        {
            var updater = Update.Set(o => o.IsDel, true)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, DateTime.Now);
            await base.UpdateOneAsync(o => o.ID.Equals(entity.ID) && o.MallID == entity.MallID && o.IsDel == false, update: updater);
        }

        public virtual async Task<UpdateResult> UpdateSingleAsync(FilterDefinition<TEntity> filter, UpdateDefinition<TEntity> update, TEntity entity)
        {
            if (filter == null)
            {
                filter = Filter.Eq(o => o.ID, entity.ID);
            }
            update = update.Set(o => o.Updator, entity.Updator);
            update = update.Set(o => o.UpdatorID, entity.UpdatorID);
            update = update.Set(o => o.UpdateTime, entity.UpdateTime);
            return await base.UpdateOneAsync(filter, update);
        }
        public virtual async Task<UpdateResult> UpdateSingleAsync(FilterDefinition<TEntity> filter, TEntity entity, List<Expression<Func<TEntity, object>>> notSetFieldList = null)
        {
            if (filter == null)
            {
                filter = Filter.Eq(o => o.ID, entity.ID);
            }
            UpdateDefinition<TEntity> updater = null;
            var propertyInfos = typeof(TEntity).GetProperties();
            var fieldNameSet = new HashSet<string>();
            if (notSetFieldList == null)
            {
                notSetFieldList = new List<Expression<Func<TEntity, object>>>();
            }
            notSetFieldList.Add(o => o.ID);
            notSetFieldList.Add(o => o.Creator);
            notSetFieldList.Add(o => o.CreatorID);
            notSetFieldList.Add(o => o.CreateTime);
            foreach (var field in notSetFieldList)
            {
                if (field != null)
                {
                    var memberExp = field.Body as MemberExpression;
                    if (memberExp != null)
                    {
                        fieldNameSet.Add(memberExp.Member.Name);
                    }
                }
            }
            foreach (var property in propertyInfos)
            {
                if (property.Name.ToUpper().Equals("ID"))
                {
                    continue;
                }
                if (fieldNameSet.Contains(property.Name))
                {
                    continue;
                }
                var value = property.GetMethod.Invoke(entity, null);
                if (updater == null)
                {
                    updater = Update.Set(property.Name, value);
                }
                else
                {
                    updater = updater.Set(property.Name, value);
                }
            }
            return await base.UpdateOneAsync(filter, updater);
        }

        public virtual async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10, ProjectionDefinition<TEntity, TEntity> projection = null, BsonValue hint = null, ReadPreference readPreference = null, bool? isDel = null)
        {
            if (isDel.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsDel, isDel.Value));
            }
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, projection, sort, pageSize, GetSkip(pageIndex, pageSize), hint, readPreference);
            return new Tuple<List<TEntity>, long>(result, count);
        }
        public virtual async Task<Tuple<List<TEntity>, long>> TupleList(Expression<Func<TEntity, bool>> filterExp = null, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sort = null, SortType sortType = SortType.Ascending, BsonValue hint = null, ReadPreference readPreference = null, int pageIndex = 1, int pageSize = 10, bool? isDel = null)
        {
            if (isDel.HasValue)
            {
                Expression<Func<TEntity, bool>> baseWhere = o => o.IsDel == isDel.Value;
                filterExp = filterExp.And(baseWhere);
            }
            long count = await CountAsync(filterExp);
            var result = await GetListAsync(filterExp, includeFieldExp, sort, sortType, pageSize, GetSkip(pageIndex, pageSize), hint, readPreference);
            return new Tuple<List<TEntity>, long>(result, count);
        }

        public virtual int GetSkip(int pageIndex, int pageSize)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            return (pageIndex - 1) * pageSize;
        }
    }

    /// <summary>
    /// 需要自动计算状态值
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class BaseRepositoryWithConvertStatus<TEntity, TKey> : BaseRepository<TEntity, TKey>
        where TEntity : BaseMPEntity, IEntity<TKey>, new()
    {
        /// <summary>
        /// 转换为实际的状态值
        /// </summary>
        /// <returns></returns>
        protected abstract void ConvertStatus(TEntity entity);

        public virtual async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> filterExp, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, bool? isDel = null)
        {
            var entity = await base.GetAsync(filterExp, includeFieldExp, sortExp, sortType, isDel);
            ConvertStatus(entity);
            return entity;
        }
        public virtual async Task<TEntity> GetAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, bool? isDel = null)
        {
            var entity = await base.GetAsync(filter, projection, sort, isDel);
            ConvertStatus(entity);
            return entity;
        }


        public override async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filterExp = null, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, int limit = 0, int skip = 0, bool? isDel = null)
        {
            var list = await base.GetListAsync(filterExp, includeFieldExp, sortExp, sortType, limit, skip, isDel);
            foreach (var item in list)
            {
                ConvertStatus(item);
            }
            return list;
        }
        public override async Task<List<TEntity>> GetListAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null, bool? isDel = null)
        {
            var list = await base.GetListAsync(filter, projection, sort, limit, skip, hint, readPreference, isDel);
            foreach (var item in list)
            {
                ConvertStatus(item);
            }
            return list;
        }

    }
    public class LBaseRepository<TEntity> : BaseRepository<TEntity, long>
        where TEntity : LBaseMPEntity, IEntity<long>, new()
    {

    }
}
