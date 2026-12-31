using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 获取可以显示在前台的卡券模板集合【C端接口】
    /// </summary>
    public class GetCouponRuleList_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long userID { get; set; }
        /// <summary>
        /// 券投放ID集合(用逗号隔开)
        /// </summary>
        public List<long> idList { get; set; }
    }
}
