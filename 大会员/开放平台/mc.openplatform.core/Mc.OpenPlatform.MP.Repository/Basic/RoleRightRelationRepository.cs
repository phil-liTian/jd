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
    /// 角色权限对应关系
    /// </summary>
    public class RoleRightRelationRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<OpenRoleAuthority, long>
    {
        #region 通过[角色ID]查询

        /// <summary>
        /// 通过[角色ID]查询
        /// </summary>
        /// <param name="RoleID">角色ID</param>
        /// <returns></returns>
        public Task<List<OpenRoleAuthority>> GetAllByRoleID(long RoleID)
        {
            var filter = Filter.Eq(nameof(OpenRoleAuthority.RoleID), RoleID);
            return this.GetListAsync(filter);
        }

        #endregion

        #region 获取数据数量

        /// <summary>
        /// 获取数据数量
        /// </summary>
        /// <param name="RoleID">角色ID</param>
        /// <returns></returns>
        public Task<long> GetByCount(long RoleID)
        {
            var filter = Filter.Eq(nameof(OpenRoleAuthority.RoleID), RoleID);
            return this.CountAsync(filter);
        }

        #endregion

        #region 批量新增

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddList(List<OpenRoleAuthority> entityList)
        {
            return this.InsertBatchAsync(entityList);
        }

        #endregion

        #region 删除全部

        /// <summary>
        /// 删除全部
        /// </summary>
        /// <param name="RoleID">角色ID</param>
        /// <returns></returns>
        public Task DeleteAll(long RoleID)
        {
            var filter = Filter.Eq(nameof(OpenRoleAuthority.RoleID), RoleID);
            return this.DeleteManyAsync(filter, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion
    }
}
