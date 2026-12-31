using Mc.Gift.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    public class GetGiftOrderRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string OrderNo { get; set; }
    }
    public class GetGiftOrderResponse : ResponseModel<GetGiftOrderModel>
    { }

    public class GetGiftOrderModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType GiftPayType { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }
    }
}
