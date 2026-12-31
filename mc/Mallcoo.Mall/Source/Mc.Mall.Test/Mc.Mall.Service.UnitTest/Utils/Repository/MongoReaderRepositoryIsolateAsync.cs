using MongoDB.Repository.Fakes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.UnitTest.Utils.Repository
{
    /// <summary>
    /// 读操作（查询）
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MongoReaderRepositoryIsolateAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 根据id获取实体
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includeFieldExp">查询字段表达式</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void GetByIDAsync(Func<TEntity> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
                GetAsyncT1ExpressionOfFuncOfT0ObjectExpressionOfFuncOfT0ObjectSortTypeBsonValueReadPreference =
                async (id, includeFieldExp, sortExp, sortType, hint, readPreference, taskEntity) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 根据条件获取实体
        /// </summary>
        /// <param name="filterExp">查询条件表达式</param>
        /// <param name="includeFieldExp">查询字段表达式</param>
        /// <param name="sortExp">排序表达式</param>
        /// <param name="sortType">排序方式</param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void GetByExpressionAsync(Func<TEntity> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
                GetAsyncExpressionOfFuncOfT0BooleanExpressionOfFuncOfT0ObjectExpressionOfFuncOfT0ObjectSortTypeBsonValueReadPreference =
                async (filterExp, includeFieldExp, sortExp, sortType, hint, readPreference, taskEntity) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 根据条件获取实体
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="sort"></param>
        /// <param name="projection"></param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void GetByFilterDefinitionAsync(Func<TEntity> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
                GetAsyncFilterDefinitionOfT0ProjectionDefinitionOfT0T0SortDefinitionOfT0BsonValueReadPreference =
                async (filter, projection, sort, hint, readPreference, taskEntity) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 根据条件获取获取列表
        /// </summary>
        /// <param name="filterExp">查询条件表达式</param>
        /// <param name="includeFieldExp">查询字段表达式</param>
        /// <param name="sortExp">排序表达式</param>
        /// <param name="sortType">排序方式</param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void GetListByExpressionAsync(Func<List<TEntity>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
                GetListAsyncExpressionOfFuncOfT0BooleanExpressionOfFuncOfT0ObjectExpressionOfFuncOfT0ObjectSortTypeInt32Int32BsonValueReadPreference =
                async (filterExp, includeFieldExp, sortExp, sortType, limit, skip, hint, readPreference, taskListEntity) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 根据条件获取获取列表
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="projection"></param>
        /// <param name="sort"></param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void GetListByFilterDefinitionAsync(Func<List<TEntity>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
               GetListAsyncFilterDefinitionOfT0ProjectionDefinitionOfT0T0SortDefinitionOfT0Int32Int32BsonValueReadPreference =
               async (filter, projection, sort, limit, skip, hint, readPreference, taskEntity) =>
               await Task.Run(action);
        }

        /// <summary>
        /// 数量
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="skip"></param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void CountByExpressionAsync(Func<long> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              CountAsyncExpressionOfFuncOfT0BooleanInt32Int32BsonValueReadPreference =
              async (filterExp, limit,skip, hint, readPreference, task) =>
              await Task.Run(action);
        }

        /// <summary>
        /// 数量
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="skip"></param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void CountByFilterDefinitionAsync(Func<long> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              CountAsyncFilterDefinitionOfT0Int32Int32BsonValueReadPreference =
              async (filter, limit,skip, hint, readPreference, task) =>
              await Task.Run(action);
        }

        /// <summary>
        /// 数量
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void ExistsByExpressionAsync(Func<bool> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              ExistsAsyncExpressionOfFuncOfT0BooleanBsonValueReadPreference =
              async (filterExp, hint, readPreference, task) =>
              await Task.Run(action);
        }

        /// <summary>
        /// 数量
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="hint">hint索引</param>
        /// <param name="readPreference">访问设置</param>
        /// <returns></returns>
        public static void ExistsByFilterDefinitionAsync(Func<bool> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              ExistsAsyncFilterDefinitionOfT0BsonValueReadPreference =
              async (filter, hint, readPreference, task) =>
              await Task.Run(action);
        }


        /// <summary>
        /// Distinct
        /// </summary>
        /// <typeparam name="TField"></typeparam>
        /// <param name="fieldExp"></param>
        /// <param name="filterExp"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public static void DistinctByExpressionAsync<TField>(Func<List<TField>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
             DistinctAsyncOf1ExpressionOfFuncOfT0M0ExpressionOfFuncOfT0BooleanReadPreference<TField>(
              async (fieldExp, filterExp, readPreference, task) =>
              await Task.Run(action)

              );
        }

        /// <summary>
        /// Distinct
        /// </summary>
        /// <typeparam name="TField"></typeparam>
        /// <param name="fieldExp"></param>
        /// <param name="filter"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public static void DistinctByFilterDefinitionAsync<TField>(Func<List<TField>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
             DistinctAsyncOf1ExpressionOfFuncOfT0M0FilterDefinitionOfT0ReadPreference<TField>(
              async (fieldExp, filter, readPreference, task) =>
              await Task.Run(action)

              );
        }

        /// <summary>
        /// Distinct
        /// </summary>
        /// <typeparam name="TField"></typeparam>
        /// <param name="field"></param>
        /// <param name="filter"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public static void DistinctByFieldDefinitionAsync<TField>(Func<List<TField>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
             DistinctAsyncOf1FieldDefinitionOfT0M0FilterDefinitionOfT0ReadPreference<TField>(
              async (field, filter, readPreference, task) =>
              await Task.Run(action)

              );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <typeparam name="TID"></typeparam>
        /// <param name="filterExp"></param>
        /// <param name="id">$group -> _id</param>
        /// <param name="group">$group</param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public static void AggregateByIDExpressionAsync<TResult, TID>(Func<List<TResult>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              AggregateAsyncOf2ExpressionOfFuncOfT0BooleanExpressionOfFuncOfT0M1ExpressionOfFuncOfIGroupingOfM1T0M0ExpressionOfFuncOfT0ObjectSortTypeInt32Int32ReadPreference<TResult, TID>(
                async (filterExp, id, group, sortExp, sortType, limit, skip, readPreference, task) =>
                    await Task.Run(action)
                );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <typeparam name="TID"></typeparam>
        /// <param name="filter"></param>
        /// <param name="id">$group -> _id</param>
        /// <param name="group">$group</param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public static void AggregateByIDFilterDefinitionAsync<TResult, TID>(Func<List<TResult>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              AggregateAsyncOf2FilterDefinitionOfT0ExpressionOfFuncOfT0M1ExpressionOfFuncOfIGroupingOfM1T0M0ExpressionOfFuncOfT0ObjectSortTypeInt32Int32ReadPreference<TResult, TID>(
                async (filterExp, id, group, sortExp, sortType, limit, skip, readPreference, task) =>
                    await Task.Run(action)
                );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <typeparam name="TID"></typeparam>
        /// <param name="filterExp"></param>
        /// <param name="group"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public static void AggregateByExpressionAsync<TResult, TID>(Func<List<TResult>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              AggregateAsyncOf2ExpressionOfFuncOfT0BooleanProjectionDefinitionOfT0M0ExpressionOfFuncOfT0ObjectSortTypeInt32Int32ReadPreference<TResult, TID>(
                async (filterExp, group, sortExp, sortType, limit, skip, readPreference, task) =>
                    await Task.Run(action)
                );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <typeparam name="TID"></typeparam>
        /// <param name="filter"></param>
        /// <param name="group"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="limit"></param>
        /// <param name="skip"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public static void AggregateByFilterDefinitionAsync<TResult, TID>(Func<List<TResult>> action)
        {
            ShimMongoReaderRepositoryAsync<TEntity, TKey>.AllInstances.
              AggregateAsyncOf2FilterDefinitionOfT0ProjectionDefinitionOfT0M0ExpressionOfFuncOfT0ObjectSortTypeInt32Int32ReadPreference<TResult, TID>(
                async (filter, group, sortExp, sortType, limit, skip, readPreference, task) =>
                    await Task.Run(action)
                );
        }

    }
}
