using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    #region 开发者权限-异步仓储

    /// <summary>
    /// 开发者权限-异步仓储
    /// </summary>
    public class DeveloperAuthorityRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DeveloperAuthority, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(DeveloperAuthority);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 通过[开发者ID]查询

        /// <summary>
        /// 通过[开发者ID]查询
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <returns></returns>
        public Task<List<DeveloperAuthority>> GetAllByDevID(long DevID)
        {
            var filter = Filter.Eq(nameof(DeveloperAuthority.DeveloperInfoID), DevID);
            return this.GetListAsync(filter);
        }

        #endregion

        #region 通过[权限ID]查询

        /// <summary>
        /// 通过[权限ID]查询
        /// </summary>
        /// <param name="AuthID">权限ID</param>
        /// <returns></returns>
        public Task<List<DeveloperAuthority>> GetAllByAuthID(long AuthID)
        {
            var filter = Filter.Eq(nameof(DeveloperAuthority.AuthorityID), AuthID);
            return this.GetListAsync(filter);
        }

        #endregion

        #region 获取数据数量

        /// <summary>
        /// 获取数据数量
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <returns></returns>
        public Task<long> GetByCount(long DevID)
        {
            var filter = Filter.Eq(nameof(DeveloperAuthority.DeveloperInfoID), DevID);
            return this.CountAsync(filter);
        }

        #endregion

        #region 批量新增

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddList(List<DeveloperAuthority> entityList)
        {
            return this.InsertBatchAsync(entityList);
        }

        #endregion

        #region 删除全部

        /// <summary>
        /// 删除全部
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <returns></returns>
        public Task DeleteAll(long DevID)
        {
            var filter = Filter.Eq(nameof(DeveloperAuthority.DeveloperInfoID), DevID);
            return this.DeleteManyAsync(filter, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion
    }

    #endregion
}
