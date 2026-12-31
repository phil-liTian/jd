using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Response
{
    /// <summary>
    /// 获取一批指定商场的资金池余额接口回参Model
    /// </summary>
    public class GetCashPoolMoneyListModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 资金池余额
        /// </summary>
        public decimal AvailableMoney { get; set; }

        /// <summary>
        /// 占用金额
        /// </summary>
        public decimal OccupyMoney { get; set; }

        /// <summary>
        /// 使用金额
        /// </summary>
        public decimal UseMoney { get; set; }

        /// <summary>
        /// 锁定金额
        /// </summary>
        public decimal LockMoney { get; set; }

        /// <summary>
        /// 使用锁定金额
        /// </summary>
        public decimal UseLockMoney { get; set; }
    }
}
