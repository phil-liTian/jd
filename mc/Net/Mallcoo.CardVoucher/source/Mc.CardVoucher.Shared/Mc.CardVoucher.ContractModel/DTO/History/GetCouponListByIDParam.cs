using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 获取猫管家投放的券模板列表参数
    /// </summary>
    public class GetCouponListByIDParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【与商户ID二者必填一项】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【与商场ID二者必填一项】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID 【商场ID同一套】
        /// </summary>
        public long UserID { get; set; }
    }
}
