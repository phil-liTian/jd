using MongoDB.Driver;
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
    /// 写操作（新增、编辑、删除）
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MongoRepositoryIsolateAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="entity">待添加数据</param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void InsertAsync(Action action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                InsertAsyncT0WriteConcern =
                async (repository,entity, writeConcern) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 批量添加数据
        /// </summary>
        /// <param name="entitys">待添加数据集合</param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void InsertBatchAsync(Action action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                InsertBatchAsyncIEnumerableOfT0WriteConcern =
                async (repository, entitys, writeConcern) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 修改单条数据
        /// 如果isUpsert 为 true ，且updateEntity继承IAutoIncr，则ID内部会自增
        /// </summary>
        /// <param name="filterExp">查询表达式</param>
        /// <param name="updateEntity">更新实体（不是replace，updateEntity不会减少原实体字段）</param>
        /// <param name="isUpsert">如果文档不存在，是否插入数据</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateOneByExpressionAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateOneAsyncExpressionOfFuncOfT0BooleanFuncOfUpdateDefinitionBuilderOfT0UpdateDefinitionOfT0BooleanWriteConcern =
                async (filterExp, updateEntity, isUpsert, writeConcern, task) =>
                await Task.Run(action);
        }


        /// <summary>
        /// 修改单条数据
        /// </summary>
        /// <param name="filterExp">查询表达式</param>
        /// <param name="update">更新内容</param>
        /// <param name="isUpsert">如果文档不存在，是否插入数据</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateOneByExpressionEntityAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateOneAsyncExpressionOfFuncOfT0BooleanT0BooleanWriteConcern =
                async (filterExp, update, isUpsert, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 修改单条数据
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="updateEntity">更新实体（不是replace，updateEntity不会减少原实体字段）</param>
        /// <param name="isUpsert">如果文档不存在，是否插入数据</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateOneByFilterDefinitionEntityAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateOneAsyncFilterDefinitionOfT0T0BooleanWriteConcern =
                async (filter, updateEntity, isUpsert, writeConcern, task) =>
                await Task.Run(action);
        }


        /// <summary>
        /// 修改单条数据
        /// </summary>
        /// <param name="filterExp">查询表达式</param>
        /// <param name="updateExp">更新内容表达式</param>
        /// <param name="isUpsert">如果文档不存在，是否插入数据</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateOneByExpressionUpdateDefinitionBuilderAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateOneAsyncExpressionOfFuncOfT0BooleanUpdateDefinitionOfT0BooleanWriteConcern =
                async (filter, update, isUpsert, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 修改单条数据
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="update">更新内容</param>
        /// <param name="isUpsert">如果文档不存在，是否插入数据</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateOneByFilterDefinitionUpdateDefinitionBuilderAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateOneAsyncFilterDefinitionOfT0UpdateDefinitionOfT0BooleanWriteConcern =
                async (filter, update, isUpsert, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 修改多条数据
        /// </summary>
        /// <param name="filterExp">查询表达式</param>
        /// <param name="update">更新内容</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateManyByExpressionAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateManyAsyncExpressionOfFuncOfT0BooleanUpdateDefinitionOfT0BooleanWriteConcern =
                async (filterExp, update, isUpsert,writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 修改多条数据
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="update">更新内容</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateManyByFilterDefinitionAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateManyAsyncFilterDefinitionOfT0UpdateDefinitionOfT0BooleanWriteConcern =
                async (filter, update, isUpsert, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 修改多条数据
        /// </summary>
        /// <param name="filterExp">查询表达式</param>
        /// <param name="updateExp">更新内容表达式</param>
        /// <param name="writeConcern">访问设置</param>
        public static void UpdateManyByExpressionUpdateDefinitionBuilderAsync(Func<UpdateResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                UpdateManyAsyncExpressionOfFuncOfT0BooleanFuncOfUpdateDefinitionBuilderOfT0UpdateDefinitionOfT0BooleanWriteConcern =
                async (filter, update, isUpsert, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并更新
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="update"></param>
        /// <param name="isUpsert"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndUpdateByExpressionUpdateDefinitionAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndUpdateAsyncExpressionOfFuncOfT0BooleanUpdateDefinitionOfT0BooleanExpressionOfFuncOfT0ObjectSortTypeWriteConcern =
                async (filterExp, update, isUpsert, sortExp, sortType, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并更新
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="updateEntity">更新实体</param>
        /// <param name="isUpsert"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndUpdateByExpressionUpdateEntityAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndUpdateAsyncExpressionOfFuncOfT0BooleanT0BooleanExpressionOfFuncOfT0ObjectSortTypeWriteConcern =
                async (filterExp, updateEntity, isUpsert, sortExp, sortType, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并更新
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="update"></param>
        /// <param name="isUpsert"></param>
        /// <param name="sort"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndUpdateByFilterDefinitionUpdateDefinitionAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndUpdateAsyncFilterDefinitionOfT0UpdateDefinitionOfT0BooleanSortDefinitionOfT0WriteConcern =
                async (filter, update, isUpsert, sort, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并更新
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="updateExp"></param>
        /// <param name="isUpsert"></param>
        /// <param name="sort"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndUpdateByExpressionUpdateDefinitionBuilderAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndUpdateAsyncExpressionOfFuncOfT0BooleanFuncOfUpdateDefinitionBuilderOfT0UpdateDefinitionOfT0BooleanSortDefinitionOfT0WriteConcern =
                async (filterExp, updateExp, isUpsert, sort, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并更新
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="updateEntity">更新实体</param>
        /// <param name="isUpsert"></param>
        /// <param name="sort"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndUpdateByFilterDefinitionUpdateEntityAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
               FindOneAndUpdateAsyncFilterDefinitionOfT0T0BooleanSortDefinitionOfT0WriteConcern =
                async (filter, updateEntity, isUpsert, sort, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并替换
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="entity"></param>
        /// <param name="isUpsert"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndReplaceByFilterDefinitionSortTypeAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndReplaceAsyncExpressionOfFuncOfT0BooleanT0BooleanExpressionOfFuncOfT0ObjectSortTypeWriteConcern =
                async (filter, entity, isUpsert, sort, sortType, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并替换
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="entity"></param>
        /// <param name="isUpsert"></param>
        /// <param name="sort"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndReplaceByFilterDefinitionAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndReplaceAsyncFilterDefinitionOfT0T0BooleanSortDefinitionOfT0WriteConcern =
                async (filter, entity, isUpsert, sort, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并替换
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="sort"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndDeleteByFilterDefinitionAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndDeleteAsyncFilterDefinitionOfT0SortDefinitionOfT0WriteConcern =
                async (filter, sort, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 找到并替换
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="writeConcern">访问设置</param>
        /// <returns></returns>
        public static void FindOneAndDeleteByExpressionAsync(Func<TEntity> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                FindOneAndDeleteAsyncExpressionOfFuncOfT0BooleanExpressionOfFuncOfT0ObjectSortTypeWriteConcern =
                async (filterExp, sortExp, sortType, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 删除单条数据
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="writeConcern">访问设置</param>
        public static void DeleteOneByIDAsync(Func<DeleteResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                DeleteOneAsyncExpressionOfFuncOfT0BooleanWriteConcern =
                async (id, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 删除多条数据
        /// </summary>
        /// <param name="filterExp">查询条件</param>
        /// <param name="writeConcern">访问设置</param>
        public static void DeleteOneByExpressionAsync(Func<DeleteResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                DeleteOneAsyncExpressionOfFuncOfT0BooleanWriteConcern =
                async (filterExp, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 删除单条数据
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="writeConcern">访问设置</param>
        public static void DeleteOneByFilterDefinitionAsync(Func<DeleteResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                DeleteOneAsyncFilterDefinitionOfT0WriteConcern =
                async (filter, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 删除多条数据
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="writeConcern">访问设置</param>
        public static void DeleteManyByFilterDefinitionAsync(Func<DeleteResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                DeleteManyAsyncExpressionOfFuncOfT0BooleanWriteConcern =
                async (filter, writeConcern, task) =>
                await Task.Run(action);
        }

        /// <summary>
        /// 修改单条数据
        /// </summary>
        /// <param name="filterExp">查询条件</param>
        /// <param name="writeConcern">访问设置</param>
        public static void DeleteManyByExpressionAsync(Func<DeleteResult> action)
        {
            ShimMongoRepositoryAsync<TEntity, TKey>.AllInstances.
                DeleteManyAsyncExpressionOfFuncOfT0BooleanWriteConcern =
                async (filterExp, writeConcern, task) =>
                await Task.Run(action);
        }


    }
}
