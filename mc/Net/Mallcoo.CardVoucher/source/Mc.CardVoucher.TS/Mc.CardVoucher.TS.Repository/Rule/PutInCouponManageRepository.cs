using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository
{
    /// <summary>
    /// 投放券管理仓储
    /// </summary>
    public class PutInCouponManageRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInCouponManage, long>
    {
        #region 通过投放券模板ID集合获取券投放详情集合

        /// <summary>
        /// 通过投放券模板ID集合获取券投放详情集合
        /// </summary>
        /// <param name="idList">投放券模板ID集合</param>
        /// <returns></returns>
        public Task<List<PutInCouponManage>> GetList(List<long> idList)
        {
            return this.GetListAsync(p => idList.Contains(p.ID));
        }

        #endregion
    }
}
