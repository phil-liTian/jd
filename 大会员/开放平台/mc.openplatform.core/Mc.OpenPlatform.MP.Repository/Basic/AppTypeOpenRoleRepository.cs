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
    /// 角色类型对应表
    /// </summary>
    public class AppTypeOpenRoleRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<AppTypeOpenRole, long>
    {
        #region 通过[应用类型ID]查询

        /// <summary>
        /// 通过[应用类型ID]查询
        /// </summary>
        /// <param name="appTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task<List<AppTypeOpenRole>> GetAllByAppTypeID(long appTypeID)
        {
            var filter = Filter.Eq(nameof(AppTypeOpenRole.AppTypeID), appTypeID);
            return this.GetListAsync(filter);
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
            var filter = Filter.Eq(nameof(AppTypeOpenRole.AppTypeID), appTypeID);
            return this.CountAsync(filter);
        }

        #endregion

        #region 批量新增

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddList(List<AppTypeOpenRole> entityList)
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
            var filter = Filter.Eq(nameof(AppTypeOpenRole.AppTypeID), appTypeID);
            return this.DeleteManyAsync(filter, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion
    }
}
