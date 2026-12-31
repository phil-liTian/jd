using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 发券接口参数
    /// </summary>
    public class SendCouponParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【必传】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 投放ID【必传】
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 创建人ID[猫管家当前登录者ID]【必传】
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称[猫管家当前登录者姓名]【必传】
        /// </summary>
        public string CreateName { get; set; }
    }
}
