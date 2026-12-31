using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.AuctionPayment
{
    /// <summary>
    /// 拍卖 入参
    /// </summary>
    public class AuctionPaymentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 项目id
        /// </summary>
        public string AID { get; set; }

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
        /// 支付成功时跳转的Url
        /// </summary>
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }
    
    /// <summary>
    /// 拍卖支付返回值
    /// </summary>
    public class AuctionPaymentResponse : ResponseModel<AuctionPaymentModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class AuctionPaymentModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 支付页地址
        /// </summary>
        public string PayOrderURL { get; set; }


    }

    
}
