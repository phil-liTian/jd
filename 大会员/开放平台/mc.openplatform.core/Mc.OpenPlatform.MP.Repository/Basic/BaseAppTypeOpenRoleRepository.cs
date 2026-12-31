using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Basic
{
    /// <summary>
    /// 基础信息类型与角色关联表
    /// </summary>
    public class BaseAppTypeOpenRoleRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<BaseAppTypeOpenRole, long>
    {
        #region 通过[应用类型ID]查询

        /// <summary>
        /// 通过[应用类型ID]查询
        /// </summary>
        /// <param name="appTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task<List<BaseAppTypeOpenRole>> GetAllByAppTypeID(long appTypeID)
        {
            var filter = Filter.Eq(nameof(BaseAppTypeOpenRole.AppTypeID), appTypeID);
            return this.GetListAsync(filter);
        }

        #endregion

        #region 基础类型中是否存在选择角色
        /// <summary>
        /// 判断基础类型中是否存在该角色
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<bool> GetByRoleId(long roleId)
        {
            var filter = Filter.Eq(nameof(BaseAppTypeOpenRole.OpenRoleID), roleId);
            long count = await base.CountAsync(filter: filter);
            return (count > 0);
        }

        #endregion

        #region 获取数据数量

        /// <summary>
        /// 获取数据数量
        /// </summary>
        /// <param name="appTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task<long> GetByCount(long appTypeID)
        {
            var filter = Filter.Eq(nameof(BaseAppTypeOpenRole.AppTypeID), appTypeID);
            return this.CountAsync(filter);
        }

        #endregion

        #region 批量新增

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddList(List<BaseAppTypeOpenRole> entityList)
        {
            return base.InsertBatchAsync(entityList);
        }

        #endregion

        #region 删除全部

        /// <summary>
        /// 删除全部
        /// </summary>
        /// <param name="appTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task DeleteAll(long appTypeID)
        {
            var filter = Filter.Eq(nameof(BaseAppTypeOpenRole.AppTypeID), appTypeID);
            return this.DeleteManyAsync(filter, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion

    }
}
