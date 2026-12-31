using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class CouponModel : ResponseModel
    {

    }

    public class CouponRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///优惠活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public string RefIDList { get; set; }

        /// <summary>
        /// 领取人Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        ///优惠名称
        /// </summary>
        public string PromotionName { get; set; }
        /// <summary>
        /// 礼包ID
        /// </summary>
        public long GiftPackageID { get; set; }

    }

}
