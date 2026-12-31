using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    #region 后台操作日志--异步仓储

    /// <summary>
    /// 后台操作日志--异步仓储
    /// </summary>
    public class MPOperatingLogRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<MPOperatingLog, string>
    {
        /// <summary>
        /// 新增操作日志
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task Add(MPOperatingLog entity)
        {
            return this.InsertAsync(entity);
        }
    } 

    #endregion
}
