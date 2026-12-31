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
    /// 权限表--异步仓储
    /// </summary>
    public class AuthorityRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<Authority, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(Authority);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 查询全部[权限分类ID]

        /// <summary>
        /// 查询全部[权限分类ID]
        /// </summary>
        /// <param name="ACID">权限分类ID</param>
        /// <returns></returns>
        public Task<List<Authority>> GetAll(long ACID)
        {
            var filter = Filter.Eq(nameof(Authority.AuthorityClassifyID), ACID);
            return this.GetListAsync(filter);
        }

        #endregion

        #region 查询全部[权限ID集合]

        /// <summary>
        /// 查询全部[权限ID集合]
        /// </summary>
        /// <param name="AuthIDList">权限ID集合</param>
        /// <returns></returns>
        public Task<List<Authority>> GetAll(List<long> AuthIDList)
        {
            return this.GetListAsync(x => AuthIDList.Contains(x.ID));
        }

        #endregion

        #region 查询[接口名称]

        /// <summary>
        /// 查询[接口名称]
        /// </summary>
        /// <param name="APIName">接口名称(例：/coupon/getCoupon)</param>
        /// <returns></returns>
        public Task<Authority> GetByAPIName(string APIName)
        {
            var filter = Filter.Eq(nameof(Authority.APIName), APIName);
            return this.GetAsync(filter);
        }

        #endregion

        #region 删除

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="AuthID">权限ID</param>
        /// <param name="DeleteID">删除操作用户ID</param>
        /// <param name="DeleteName">删除操作用户姓名</param>
        /// <returns></returns>
        public async Task Delete(long AuthID, long DeleteID, string DeleteName)
        {
            if (AuthID < 1) { return; }
            var contentBefore = await this.GetAsync(x => x.ID == AuthID);

            await this.DeleteOneAsync(AuthID);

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
        public async Task Modify(Authority entity)
        {
            if (entity.ID < 1) { return; }
            var filter = Filter.Eq(nameof(AuthorityClassify.ID), entity.ID);
            var contentBefore = this.GetAsync(filter);

            var update = Update.Set(nameof(Authority.Name), entity.Name)
                .Set(nameof(Authority.AuthorityClassifyID), entity.AuthorityClassifyID)
                .Set(nameof(Authority.APIName), entity.APIName)
                .Set(nameof(Authority.APIDesc), entity.APIDesc)
                .Set(nameof(Authority.IsRedirect), entity.IsRedirect)
                .Set(nameof(Authority.UpdateID), entity.UpdateID)
                .Set(nameof(Authority.UpdateName), entity.UpdateName)
                .Set(nameof(Authority.UpdateTime), entity.UpdateTime);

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
        public async Task Add(Authority entity)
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
