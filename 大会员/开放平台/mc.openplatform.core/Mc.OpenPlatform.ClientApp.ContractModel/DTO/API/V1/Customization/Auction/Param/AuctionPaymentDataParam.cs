using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Acution
{
    /// <summary>
    /// 拍卖下单支付
    /// </summary>
    public class AuctionPaymentDataParam : BaseParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        ///  过期时间（分钟）默认15分钟
        /// </summary>
        public int ExpireMintues { get; set; } = 15;

        /// <summary>
        /// 订单标题
        /// </summary>
        public string OrderDes { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 项目id
        /// </summary>
        public string ProjectID { get; set; }

        /// <summary>
        /// 支付成功时跳转的Url
        /// </summary>
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


        public AuctionPaymentDataParam()
        {
            CreateTime = DateTime.Now;
        }
    }
}
