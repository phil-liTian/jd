using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 券撤销核销--异步仓储
    /// </summary>
    public class CouponCancelUseRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<CouponCancelUse, string>
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddList(List<CouponCancelUse> entityList)
        {
            return this.InsertBatchAsync(entityList);
        }

        /// <summary>
        /// 查询券撤销核销唯一数据
        /// </summary>
        /// <param name="AppID"></param>
        /// <param name="CancelUseTraceID"></param>
        /// <returns></returns>
        public Task<CouponCancelUse> Get(string AppID, string CancelUseTraceID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(CouponCancelUse.AppID), AppID),
                Filter.Eq(nameof(CouponCancelUse.CancelUseTraceID), CancelUseTraceID),
                Filter.Eq(nameof(CouponCancelUse.IsSuccess), true));
            return this.GetAsync(filter);
        }
    }
}
