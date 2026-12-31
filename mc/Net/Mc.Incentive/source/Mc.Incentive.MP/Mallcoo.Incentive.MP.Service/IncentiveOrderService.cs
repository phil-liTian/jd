using Mc.Incentive.Entity;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.MP.Repository.Record;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 参与记录
    /// </summary>
    public class IncentiveOrderService
    {
        #region 仓储
        /// <summary>
        /// 订单-异步仓储
        /// </summary>
        private IncentiveOrderRepositoryAsync orderSync
        {
            get { return RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>(); }
        }

        #endregion

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Tuple<List<IncentiveOrder>, long>> GetList_Async(SelOrderParam param)
        {
            return await orderSync.GetList_Async(param: param);
        }

    }
}
