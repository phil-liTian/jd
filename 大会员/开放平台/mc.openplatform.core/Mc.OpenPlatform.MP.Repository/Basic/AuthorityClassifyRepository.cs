using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    /// <summary>
    /// 权限分类-异步仓储
    /// </summary>
    public class AuthorityClassifyRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<AuthorityClassify, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(AuthorityClassify);

        /// <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<AuthorityClassify> filter;

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 查询所有

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <returns></returns>
        public Task<List<AuthorityClassify>> GetAll()
        {
            return this.GetListAsync(Filter.Empty);
        }

        #endregion

        #region 查询[权限分类名称]

        /// <summary>
        /// 查询[权限分类名称]
        /// </summary>
        /// <param name="Name">权限分类名称</param>
        /// <returns></returns>
        public Task<long> GetByName(string Name)
        {
            filter = Filter.Eq(nameof(AuthorityClassify.Name), Name);
            return this.CountAsync(filter);
        } 

        #endregion

        #region 删除

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ACID">权限分类ID</param>
        /// <param name="DeleteID">删除操作用户ID</param>
        /// <param name="DeleteName">删除操作用户姓名</param>
        /// <returns></returns>
        public async Task Delete(long ACID, long DeleteID, string DeleteName)
        {
            if (ACID < 1) { return; }
            var contentBefore = await this.GetAsync(x => x.ID == ACID);

            await this.DeleteOneAsync(ACID);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                MallID = 0,
                OperatingID = DeleteID,
                OperatingName = DeleteName,
                OperatingTime = DateTime.Now,
                TableName = TableName,
                Type = MPLogType.Delete
            });

            #endregion
        }

        #endregion

        #region 修改

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Modify(AuthorityClassify entity)
        {
            if (entity.ID < 1) { return; }
            filter = Filter.Eq(nameof(AuthorityClassify.ID), entity.ID);

            var contentBefore = this.GetAsync(filter);

            var update = Update.Set(nameof(AuthorityClassify.Name), entity.Name)
                .Set(nameof(DeveloperInfo.UpdateID), entity.UpdateID)
                .Set(nameof(DeveloperInfo.UpdateName), entity.UpdateName)
                .Set(nameof(DeveloperInfo.UpdateTime), entity.UpdateTime);

            await this.UpdateOneAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = entity,
                MallID = 0,
                OperatingID = entity.UpdateID,
                OperatingName = entity.UpdateName,
                OperatingTime = entity.UpdateTime,
                TableName = TableName,
                Type = MPLogType.Update
            });

            #endregion
        }

        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(AuthorityClassify entity)
        {
            entity.UpdateID = entity.CreateID;
            entity.UpdateName = entity.CreateName;
            entity.UpdateTime = entity.CreateTime;
            await this.InsertAsync(entity);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = entity,
                MallID = 0,
                OperatingID = entity.CreateID,
                OperatingName = entity.CreateName,
                OperatingTime = entity.CreateTime,
                TableName = TableName,
                Type = MPLogType.Add
            });

            #endregion
        } 

        #endregion
    }
}
