using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 查询用户在商户的每日核销统计数据接口参数
    /// </summary>
    public class GetDailyUserToShopVerifyStatisticsParam : Raven.Rpc.IContractModel.RequestModel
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
        /// 商户ID
        /// </summary>
        public long shopID { get; set; }
    }
}
