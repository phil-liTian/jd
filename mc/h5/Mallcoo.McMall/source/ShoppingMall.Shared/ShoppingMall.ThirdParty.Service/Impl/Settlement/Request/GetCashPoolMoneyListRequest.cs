using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Request
{
    /// <summary>
    /// 获取一批指定商场的资金池余额接口入参
    /// </summary>
    public class GetCashPoolMoneyListRequest : BaseSettlementRequest
    {
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public int CashPlatformID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 服务商
        /// </summary>
        public string ISPNO { get; set; }
    }
}
