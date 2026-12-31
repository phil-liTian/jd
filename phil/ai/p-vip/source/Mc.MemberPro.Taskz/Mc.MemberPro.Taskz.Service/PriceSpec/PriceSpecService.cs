using Mc.MemberPro.Entity;
using Mc.MemberPro.Taskz.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 价格规格 service
    /// </summary>
    public class PriceSpecService
    {
        #region 初始化
        /// <summary>
        /// 价格规格 - 异步仓储
        /// </summary>
        private readonly PriceSpecRepositoryAsync PriceSpecRepAsync;

        public PriceSpecService(PriceSpecRepositoryAsync priceSpecRepositoryAsync)
        {
            this.PriceSpecRepAsync = priceSpecRepositoryAsync;
        }
        #endregion

        /// <summary>
        /// 获取价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="specID"></param>
        /// <returns></returns>
        public async Task<PriceSpec> GetByID(long mallID, long specID)
        {
            return await PriceSpecRepAsync.GetByID(mallID, specID);
        }
    }
}
