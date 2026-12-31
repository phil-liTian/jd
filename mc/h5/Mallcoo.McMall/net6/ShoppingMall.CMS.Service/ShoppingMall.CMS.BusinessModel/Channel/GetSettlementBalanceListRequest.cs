using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取指定渠道的资金池信息集合
    /// </summary>
    public class GetSettlementBalanceListRequest
    {
        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }
    }
}
