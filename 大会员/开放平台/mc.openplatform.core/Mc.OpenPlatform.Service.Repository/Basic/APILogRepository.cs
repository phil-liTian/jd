using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.Basic
{
    /// <summary>
    /// 接口日志-异步仓储
    /// </summary>
    public class APILogRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<APILog, string>
    {
        #region 初始化

        /// <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<APILog> filter;

        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task Add(APILog entity)
        {
            return this.InsertAsync(entity);
        } 

        #endregion
    }
}
