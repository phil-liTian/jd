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
    /// <summary>
    /// 开发者角色
    /// </summary>
    public class DeveloperRoleRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DeveloperRole, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(DeveloperRole);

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
        /// <param name="DIID">开发者ID</param>
        /// <returns></returns>
        public Task<List<DeveloperRole>> GetAllByDIID(long DIID)
        {
            var filter = Filter.Eq(nameof(DeveloperRole.DeveloperInfoID), DIID);
            return this.GetListAsync(filter);
        }

        #endregion

        #region 通过[角色ID]查询

        /// <summary>
        /// 通过[权限ID]查询
        /// </summary>
        /// <param name="RoleID">角色ID</param>
        /// <returns></returns>
        public Task<List<DeveloperRole>> GetAllByRoleID(long RoleID)
        {
            var filter = Filter.Eq(nameof(DeveloperRole.RoleID), RoleID);
            return this.GetListAsync(filter);
        }

        #endregion

        #region 获取数据数量

        /// <summary>
        /// 获取数据数量
        /// </summary>
        /// <param name="DIID">开发者ID</param>
        /// <returns></returns>
        public Task<long> GetByCount(long DIID)
        {
            var filter = Filter.Eq(nameof(DeveloperRole.DeveloperInfoID), DIID);
            return this.CountAsync(filter);
        }

        #endregion

        #region 批量新增

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddList(List<DeveloperRole> entityList)
        {
            return this.InsertBatchAsync(entityList);
        }

        #endregion

        #region 删除全部

        /// <summary>
        /// 删除全部
        /// </summary>
        /// <param name="DIID">开发者ID</param>
        /// <returns></returns>
        public Task DeleteAll(long DIID)
        {
            var filter = Filter.Eq(nameof(DeveloperRole.DeveloperInfoID), DIID);
            return this.DeleteManyAsync(filter, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion


    }
}
